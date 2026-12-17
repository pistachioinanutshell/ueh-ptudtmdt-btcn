const express = require("express");
const router = express.Router();
const { supabase, isConfigured } = require("../lib/supabaseClient");

function ensureConfigured(req, res, next) {
  if (!isConfigured) {
    return res.status(503).json({
      error: "Supabase chưa được cấu hình. Hãy điền SUPABASE_URL và SUPABASE_PUBLISHABLE_KEY trong file .env rồi khởi động lại Server."
    });
  }
  next();
}

router.use(ensureConfigured);

// GET /api/db/companies
router.get("/companies", async (req, res) => {
  const { data, error } = await supabase
    .from("companies")
    .select("*")
    .order("symbol", { ascending: true });

  if (error) return res.status(500).json({ error: error.message });
  res.json(data);
});

// POST /api/db/companies
router.post("/companies", async (req, res) => {
  const symbol = String(req.body.symbol || "").trim().toUpperCase();
  const name = String(req.body.name || "").trim();
  const sector = String(req.body.sector || "Other").trim();

  if (!symbol || !name) {
    return res.status(400).json({ error: "Vui lòng nhập mã và tên công ty." });
  }

  const { data, error } = await supabase
    .from("companies")
    .insert({ symbol, name, sector })
    .select()
    .single();

  if (error) {
    const status = error.code === "23505" ? 409 : 400;
    return res.status(status).json({ error: error.message });
  }
  res.status(201).json(data);
});

// PUT /api/db/companies/:symbol
router.put("/companies/:symbol", async (req, res) => {
  const updates = {};
  if (req.body.name !== undefined) updates.name = String(req.body.name).trim();
  if (req.body.sector !== undefined) updates.sector = String(req.body.sector).trim();

  if (Object.keys(updates).length === 0) {
    return res.status(400).json({ error: "Không có thông tin cần cập nhật." });
  }

  const { data, error } = await supabase
    .from("companies")
    .update(updates)
    .eq("symbol", String(req.params.symbol).toUpperCase())
    .select()
    .maybeSingle();

  if (error) return res.status(400).json({ error: error.message });
  if (!data) return res.status(404).json({ error: "Không tìm thấy công ty." });
  res.json(data);
});

// DELETE /api/db/companies/:symbol
router.delete("/companies/:symbol", async (req, res) => {
  const { data, error } = await supabase
    .from("companies")
    .delete()
    .eq("symbol", String(req.params.symbol).toUpperCase())
    .select()
    .maybeSingle();

  if (error) return res.status(400).json({ error: error.message });
  if (!data) return res.status(404).json({ error: "Không tìm thấy công ty." });
  res.json({ message: "Đã xóa công ty khỏi Supabase.", company: data });
});

module.exports = router;
