using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NuGet.Protocol.Core.Types;
using Pawchums.Areas.Identity.Data;
using Pawchums.Models;
using System.Linq;
using System.Linq.Expressions;
using Pawchums.Repositories;
using SendGrid.Helpers.Mail;
using System;
using System.Configuration;
using System.IO;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Text;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Pawchums.Controllers
{
    public class RequestrescuesController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IRequestRescueRepository _requestRescueRepository; 
        private readonly ILogger<RequestrescuesController> _logger;
        private readonly UserManager<PawchumsUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly IWebHostEnvironment _environment;
        public RequestrescuesController(IRequestRescueRepository requestRescueRepository, ILogger<RequestrescuesController> logger, UserManager<PawchumsUser> userManager, IEmailSender emailSender, IWebHostEnvironment environment, HttpClient httpClient)
        {
            //dependency injection
            _requestRescueRepository = requestRescueRepository;
            _logger = logger;
            _userManager = userManager;
            _emailSender = emailSender;
            _environment = environment;
            _httpClient = httpClient;
        }

        // GET: RescueRequests
        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Fetching all rescue requests.");
            var requests = await _requestRescueRepository.GetAllAsync();
            var sortedRequests = requests.OrderByDescending(r => r.RequestDate); //sort by date
            return View(sortedRequests);
        }

        // GET: RescueRequests/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            _logger.LogInformation("Fetching details for rescue request with ID {Id}.", id);
            var rescueRequest = await _requestRescueRepository.GetByIdAsync(id);
            if (rescueRequest == null)
            {
                _logger.LogWarning("Rescue request with ID {Id} not found.", id);
                return NotFound();
            }
            return View(rescueRequest);
        }

        // GET: RescueRequests/Create
        public IActionResult Create()
        {
            return View(new RequestrescueViewModel());
        }

        // POST: RescueRequests/Create
        [HttpPost]
        public async Task<IActionResult> Create(RequestrescueViewModel viewModel)
        {
            if (viewModel.Picture != null && viewModel.Picture.Length > 0)
            {
                _logger.LogInformation("Creating a new rescue request.");
                var fileName = Path.GetFileNameWithoutExtension(viewModel.Picture.FileName);
                var extension = Path.GetExtension(viewModel.Picture.FileName);
                var uniqueFileName = $"{fileName}_{Guid.NewGuid()}{extension}";

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", uniqueFileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await viewModel.Picture.CopyToAsync(stream);
                }

                var model = new Requestrescue
                {
                    Title = viewModel.Title,
                    Location = viewModel.Location,
                    Picture = "/images/" + uniqueFileName,
                    Description = viewModel.Description,
                    ContactNo = viewModel.ContactNo,
                    Status = viewModel.Status,
                    RequestDate = viewModel.RequestDate
                };

                await _requestRescueRepository.AddAsync(model);
                _logger.LogInformation("Rescue request created successfully.");
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // GET: RescueRequests/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            _logger.LogInformation("Fetching rescue request with ID {Id} for editing.", id);
            var rescueRequest = await _requestRescueRepository.GetByIdAsync(id);
            if (rescueRequest == null)
            {
                _logger.LogWarning("Rescue request with ID {Id} not found.", id);
                return NotFound();
            }

            var viewModel = new RequestrescueViewModel
            {
                Id = rescueRequest.Id,
                Title = rescueRequest.Title,
                Location = rescueRequest.Location,
                Description = rescueRequest.Description,
                ContactNo = rescueRequest.ContactNo,
            };

            return View(viewModel);
        }
        // GET: Requestrescue/Initiate/5
        [Authorize(Roles = "Rescuer")]
        public async Task<IActionResult> Initiate(Guid id)
        {
            var request = await _requestRescueRepository.GetByIdAsync(id);
            //now request variable has access to all property inside RequestRescue model
            if (request == null)
            {
                return NotFound();
            }

            if (User?.Identity?.Name == null)
            {
                _logger.LogWarning("User identity is null.");
                return Unauthorized();
            }
            
            request.Status = "Pending";
            request.RescuerId = User.Identity.Name; // Assuming the rescuer is the logged-in user
            //RescuerId property of Requestrescue model is set as Name of the rescuer logged in.
            _logger.LogInformation("RescuerId {RescuerId} set for request {RequestId}", request.RescuerId, request.Id);
            await _requestRescueRepository.UpdateAsync(request);
            //1.Request ID: The Id property of the Requestrescue object, which is a Guid, uniquely identifies the rescue request. This ID is generated when the request is created and remains unchanged.
            //2.Rescuer ID: The RescuerId property is assigned the identity of the rescuer who initiated the request. This property is used to keep track of which rescuer is handling the request.
            return RedirectToAction(nameof(YourOperations)); // Redirect to a list of requests
        }

        //Now lets create an action method to show Rescuer his Operations list
        [Authorize(Roles = "Rescuer")]
        public async Task<IActionResult> YourOperations()
        {
            if(User?.Identity?.Name == null)
            {
                _logger.LogWarning("User ideneity is null");
                return Unauthorized();
            }
            var rescuerId = User.Identity.Name;
            _logger.LogInformation("Fetching operations for rescuer {RescuerId}", rescuerId);
            //fetch the posts or requests using GetAllAsync() method for that rescuer
            var requests = await _requestRescueRepository.GetAllAsync();
            //below we check if the rescuerId matches for the post requested and then only
            //display that post to rescuer and also if its status is pending
            var rescuerRequests = requests.Where(r => r.RescuerId == rescuerId && r.Status == "Pending");
            return View(rescuerRequests);

        }
        [HttpGet]
        public async Task<IActionResult> ActivateRescuer(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("UserId is null or empty.");
                return BadRequest("UserId is required.");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found.", userId);
                return NotFound("User not found.");
            }

            var roleExists = await _userManager.IsInRoleAsync(user, "Rescuer");
            if (roleExists)
            {
                _logger.LogInformation("User with ID {UserId} is already in the 'Rescuer' role.", userId);
                return BadRequest("User is already a rescuer.");
            }

            var result = await _userManager.AddToRoleAsync(user, "Rescuer");
            if (!result.Succeeded)
            {
                _logger.LogError("Failed to assign 'Rescuer' role to user with ID {UserId}. Errors: {Errors}", userId, string.Join(", ", result.Errors.Select(e => e.Description)));
                return BadRequest("Failed to assign role.");
            }
            // Send email notification to the user
            var subject = "Your Account is Now Verified";
            var message = $"Dear {user.FirstName},\n\n" +
                          "Your account has been verified and you have been assigned the role of rescuer.\n" +
                          "HAPPY RESCUING!\n\n" +
                          "Best regards,\nPawchums Team"+
                          "Please note that you need to logout and relogin to your account to login as a Rescuer.";
            await _emailSender.SendEmailAsync(user.Email, subject, message);

            _logger.LogInformation("User with ID {UserId} has been assigned the 'Rescuer' role.", userId);
            return Ok("User has been activated as a rescuer.");
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteRescue(Guid id)
        {
            _logger.LogInformation("Completing rescue for request with ID {Id}.", id);
            var request = await _requestRescueRepository.GetByIdAsync(id);
            if (request == null)
            {
                _logger.LogWarning("Rescue request with ID {Id} not found.", id);
                return NotFound();
            }

            await _requestRescueRepository.DeleteAsync(id);
            _logger.LogInformation("Rescue request with ID {Id} completed and deleted successfully.", id);
            return RedirectToAction(nameof(Index));
        }
        // POST: RescueRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, RequestrescueViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                _logger.LogWarning("Mismatched ID in edit request. Expected {ExpectedId}, but got {ActualId}.", viewModel.Id, id);
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var rescueRequest = await _requestRescueRepository.GetByIdAsync(id);
                    if (rescueRequest == null)
                    {
                        _logger.LogWarning("Rescue request with ID {Id} not found.", id);
                        return NotFound();
                    }

                    rescueRequest.Title = viewModel.Title;
                    rescueRequest.Location = viewModel.Location;
                    rescueRequest.Description = viewModel.Description;
                    rescueRequest.ContactNo = viewModel.ContactNo;
                    rescueRequest.RequestDate = viewModel.RequestDate; //new property
                    if (viewModel.Picture != null && viewModel.Picture.Length > 0)
                    {
                        var fileExtension = Path.GetExtension(viewModel.Picture.FileName).ToLower();
                        if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                        {
                            var fileName = Guid.NewGuid().ToString() + fileExtension;
                            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);
                            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await viewModel.Picture.CopyToAsync(stream);
                            }

                            rescueRequest.Picture = "/images/" + fileName;
                        }
                        else
                        {
                            _logger.LogWarning("Invalid file type for picture. Only JPG, JPEG, and PNG files are allowed.");
                            ModelState.AddModelError("Picture", "Only JPG, JPEG, and PNG files are allowed.");
                            return View(viewModel);
                        }
                    }

                    await _requestRescueRepository.UpdateAsync(rescueRequest);
                    _logger.LogInformation("Rescue request with ID {Id} updated successfully.", id);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating rescue request with ID {Id}.", id);
                    if (await _requestRescueRepository.GetByIdAsync(id) == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(viewModel);
        }
        [HttpGet]
        public async Task<IActionResult> OurRescuers()
        {
            var rescuers = await _userManager.GetUsersInRoleAsync("Rescuer");
            var rescuerProfiles = rescuers.Select(user => new RescuerProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                ProfilePicture = user.ProfilePicture,
                Experience = user.Experience,
                ContactNo = user.Contact_no,
                RescuesCompleted = user.RescuesCompleted,
                QrScanner = user.QrScanner
                
            }).OrderByDescending(r => r.RescuesCompleted).ToList();

            return View(rescuerProfiles);
        }
        [Authorize(Roles = "Rescuer")]
        public IActionResult SubmitProofOfCompletion(Guid id)
        {
            var viewModel = new ProofOfCompletionViewModel
            {
                RescuerId = id,
                CompletionDate = DateTime.Now
            };
            return View(viewModel);
        }

        [HttpPost]
        [Authorize(Roles = "Rescuer")]
        public async Task<IActionResult> SubmitProofOfCompletion(ProofOfCompletionViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var request = await _requestRescueRepository.GetByIdAsync(viewModel.RescuerId);

                if (request == null)
                {
                    return NotFound();
                }
                if (viewModel.CompletionProofPicture != null)
                {
                    request.CompletionProofPicture = await SaveFileAsync(viewModel.CompletionProofPicture);
                }              
                request.CompletionDate = viewModel.CompletionDate;
                request.CompletionDescription = viewModel.CompletionDescription;
                request.Status = "Awaiting Verification";

                 await _requestRescueRepository.UpdateAsync(request);
                var rescuers = await _userManager.GetUsersInRoleAsync("Rescuer");             
                    // Send email to admin
                var adminEmail = "rajneupane635@gmail.com";
                var subject = "Rescue Completion Verification Required";
                var message = $"A rescuer has submitted proof of completion for the rescue request with ID {request.Id}.\n\n" +
                              $"Rescuer Name:{rescuers.First()} "+  
                              $"Completion Date: {request.CompletionDate}\n" +
                              $"Description: {request.CompletionDescription}\n" +
                              $"Proof Picture: {request.CompletionProofPicture}  \n\n" +
                              $"Please verify the completion by clicking the link below:\n" +
                              $"<a href='https://localhost:7091/Requestrescues/VerifyCompletion/{request.Id}'>Verify Completion</a>";

                await _emailSender.SendEmailAsync(adminEmail, subject, message);

                return RedirectToAction(nameof(YourOperations));
            }

            return View(viewModel);
        }
        /*[Authorize(Roles = "Admin")]*/
        public async Task<IActionResult> VerifyCompletion(Guid id)
        {
            var request = await _requestRescueRepository.GetByIdAsync(id);
            if (request == null)
            {
                return NotFound();
            }

            request.Status = "Completed";
            await _requestRescueRepository.UpdateAsync(request);

            // Update RescuesCompleted property
            if (request.RescuerId != null)
            {
                var rescuer = await _userManager.FindByNameAsync(request.RescuerId);
                if (rescuer != null)
                {
                    rescuer.RescuesCompleted += 1;
                    await _userManager.UpdateAsync(rescuer);
                    _logger.LogInformation($"Rescuer {rescuer.UserName} has completed {rescuer.RescuesCompleted} rescues.");
                }
            }

            // Delete the request
            await _requestRescueRepository.DeleteAsync(id);

            return Ok();
        }
        private async Task<string> SaveFileAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);
            var filePath = Path.Combine(uploadsFolder, file.FileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            return $"{baseUrl}/uploads/{file.FileName}";
        }
        // GET: RescueRequests/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            _logger.LogInformation("Fetching rescue request with ID {Id} for deletion.", id);
            var rescueRequest = await _requestRescueRepository.GetByIdAsync(id);
            if (rescueRequest == null)
            {
                _logger.LogWarning("Rescue request with ID {Id} not found.", id);
                return NotFound();
            }
            return View(rescueRequest);
        }
        //Get Support Rescuer
        [HttpGet]
        public async Task<IActionResult> ViewQrScanner()
        {
            _logger.LogInformation("Displaying QR of the rescuer");
            var rescuers = await _userManager.GetUsersInRoleAsync("Rescuer");
            var rescuerProfile = rescuers.Select(user => new RescuerProfileViewModel
            {
                QrScanner = user.QrScanner
            }).FirstOrDefault();

            if (rescuerProfile == null || string.IsNullOrEmpty(rescuerProfile.QrScanner))
            {
                _logger.LogWarning("No QR scanner found for the rescuer.");
                return NotFound("QR scanner not found.");
            }

            return View(rescuerProfile);
        }
        [HttpGet]
        public async Task<Dictionary<string,object>> FetchRescuerInfoAsync()
        {
            _logger.LogInformation("Fetching rescuer information.");
            try
            {
                var user = new
                {
                    Name = "Raj",
                    Age = 30,
                    Contact_no = "9860874684"
                };
                var apiKey = "randomApiKey";
                var jsonData = new
                {
                    httpMethod = "GET",
                    url = "http://localhost:3000/user",
                    contentType = "application/x-www-form-urlencoded",
                    queryStringParameter = new
                    {
                        contactNumber = new
                        {
                            source = "user.Contact_no"
                        }
                    },
                    headers = new
                    {
                        Authorization = new
                        {
                            source = "apiKey"
                        }
                    }
                };
                var jsonString = JsonConvert.SerializeObject(jsonData);
                _logger.LogInformation("json string is {jsonString}:", jsonString);
                var requestConfig = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString);
                Console.WriteLine(requestConfig);
                _logger.LogInformation("request config is {requestConfig}:", requestConfig);
                string url = requestConfig["url"].ToString();
                if (requestConfig.ContainsKey("queryStringParameter"))
                {
                    var queryParams = new List<String>();
                    var queryStringParams = ((JObject)requestConfig["queryStringParameter"]).ToObject<Dictionary<string, object>>();
                    foreach (var param in queryStringParams)
                    {
                        if (param.Value.ToString().Contains("user.Contact_no"))
                        {
                            queryParams.Add($"{param.Key}={user.Contact_no}");
                        }
                    }
                    if (queryParams.Any())
                    {
                        url = $"{url}?{string.Join("&", queryParams)}";
                    }
                }
                    _logger.LogInformation("Constructed Url:{url}", url);
                    //Create the HTTP Request
                    using var request = new HttpRequestMessage(new HttpMethod(requestConfig["httpMethod"].ToString()), url);
                    if (requestConfig.ContainsKey("headers"))
                    {
                        var headers = ((JObject)requestConfig["headers"]).ToObject<Dictionary<string, object>>();
                        foreach (var header in headers)
                        {
                            if (header.Key == "Authorization" && header.Value.ToString().Contains("apiKey"))
                            {
                                request.Headers.Add("Authorization", $"Bearer {apiKey}");
                            }
                            else
                            {
                                request.Headers.Add(header.Key, header.Value.ToString());
                            }
                        }
                    }
                    // Add content if applicable
                    if (requestConfig.ContainsKey("contentType") && !string.IsNullOrEmpty(requestConfig["contentType"].ToString()))
                    {
                        if (requestConfig.ContainsKey("body") && !string.IsNullOrEmpty(requestConfig["body"].ToString()))
                        {
                            var content = new StringContent(requestConfig["body"].ToString(), Encoding.UTF8, requestConfig["contentType"].ToString());
                            request.Content = content;
                        }
                    }
                    // Send the HTTP request
                    _logger.LogInformation("Sending HTTP request to {Url}", url);
                    var response = await _httpClient.SendAsync(request);
                    response.EnsureSuccessStatusCode();

                    var responseBody = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("Received response: {ResponseBody}", responseBody);
                    var responseConfigJObject = JObject.FromObject(response);
                    var finalResult = ConvertToDynamicDictionary(responseConfigJObject);
                    return finalResult;
                }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching rescuer information.");
                return null;
            }
        }

        //Binary search action
        public async Task<IActionResult> Search(string title)
        {
            if (string.IsNullOrEmpty(title))
            {
                return RedirectToAction(nameof(Index));
            }

            var rescue = await _requestRescueRepository.SearchByTitleAsync(title);
            if (rescue == null)
            {
                return View("NotFound");
            }

            return View("Details", rescue);
        }
        // POST: RescueRequests/Delete/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            _logger.LogInformation("Deleting rescue request with ID {Id}.", id);
            await _requestRescueRepository.DeleteAsync(id);
            _logger.LogInformation("Rescue request with ID {Id} deleted successfully.", id);
            return RedirectToAction(nameof(Index));
        }
        private Dictionary<string, object> ConvertToDynamicDictionary(JObject jObject)
        {
            var dictionary = new Dictionary<string, object>();

            foreach (var property in jObject.Properties())
            {
                dictionary[property.Name] = ConvertJTokenToValue(property.Value);
            }

            return dictionary;
        }
        private object ConvertJTokenToValue(JToken token)
        {
            return token.Type switch
            {
                JTokenType.Object => ConvertToDynamicDictionary((JObject)token),
                JTokenType.Array => token.Select(ConvertJTokenToValue).ToList(),
                _ => token.ToObject<object>()
            };
        }
    }

    }


