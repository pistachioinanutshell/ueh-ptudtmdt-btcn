// chat-server.js
// Server chat độc lập sử dụng Socket.IO
const http = require("http");
const fs = require("fs");
const path = require("path");
const { Server } = require("socket.io");

const PORT = process.env.CHAT_PORT || 3001;
const clientFile = path.join(__dirname, "chat-client.html");

const server = http.createServer((req, res) => {
  fs.readFile(clientFile, (error, content) => {
    if (error) {
      res.writeHead(500, { "Content-Type": "text/plain; charset=utf-8" });
      return res.end("Không thể tải chat-client.html");
    }
    res.writeHead(200, { "Content-Type": "text/html; charset=utf-8" });
    res.end(content);
  });
});

const io = new Server(server);

io.on("connection", (socket) => {
  console.log("Client connected:", socket.id);

  socket.on("chat message", (data) => {
    const message = String(data?.message || "").trim().slice(0, 500);
    const username = String(data?.username || "Khách").trim().slice(0, 30);

    if (!message) return;

    // Phát thông điệp đến tất cả Client đang kết nối
    io.emit("chat message", {
      username,
      message,
      time: new Date().toLocaleTimeString("vi-VN")
    });
  });

  socket.on("disconnect", () => {
    console.log("Client disconnected:", socket.id);
  });
});

server.listen(PORT, () => {
  console.log(`Chat server running at http://localhost:${PORT}`);
});
