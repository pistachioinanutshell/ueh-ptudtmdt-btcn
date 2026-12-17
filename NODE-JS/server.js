require("dotenv").config();

const path = require("path");
const express = require("express");
const http = require("http");
const { Server } = require("socket.io");

const companyRoutes = require("./routes/companyRoutes");
const supabaseCompanyRoutes = require("./routes/supabaseCompanyRoutes");
const { getAllCompanies } = require("./data/companyProvider");

const app = express();
const server = http.createServer(app);
const io = new Server(server);

const PORT = process.env.PORT || 8080;

// Middleware: đọc dữ liệu JSON và dữ liệu form
app.use(express.json());
app.use(express.urlencoded({ extended: true }));

// Phục vụ file tĩnh trong thư mục public qua URL /static
app.use("/static", express.static(path.join(__dirname, "public")));

// View engine EJS
app.set("view engine", "ejs");
app.set("views", path.join(__dirname, "views"));

// Trang chủ
app.get("/", (req, res) => {
  res.render("index", {
    title: "Node.js + Express Demo",
    companies: getAllCompanies()
  });
});

// REST API routes
app.use("/api", companyRoutes);
// Supabase CRUD API: bo sung, khong thay the API in-memory cu
app.use("/api/db", supabaseCompanyRoutes);

// Socket.IO: chat real-time
io.on("connection", (socket) => {
  socket.on("chat message", (message) => {
    const cleanMessage = String(message || "").trim().slice(0, 500);
    if (cleanMessage) io.emit("chat message", cleanMessage);
  });
});

server.listen(PORT, () => {
  console.log(`Server running: http://localhost:${PORT}`);
  console.log(`Build: ${process.env.BUILD || "not set"}`);
});
