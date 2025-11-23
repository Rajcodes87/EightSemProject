const express = require('express');
const app = express();
const port = 3000;

// Create a mock API route
app.get('/user', (req, res) => {
    // Respond with a JSON object
    res.json({
        name: "raj",
        age: "24",
        role: "rescuer"
    });
});

// Start the server
app.listen(port, () => {
    console.log(`Mock API running at http://localhost:${port}`);
});
