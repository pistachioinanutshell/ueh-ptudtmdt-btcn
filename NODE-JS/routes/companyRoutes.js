const express = require("express");
const router = express.Router();

const {
  getAllCompanies,
  findBySymbol,
  searchByName,
  createCompany,
  updateCompany,
  deleteCompany
} = require("../data/companyProvider");

// GET /api/companies
router.get("/companies", (req, res) => {
  res.json(getAllCompanies());
});

// GET /api/companies/name/:substring
// Đặt route này trước /companies/:symbol để tránh nhầm "name" là symbol.
router.get("/companies/name/:substring", (req, res) => {
  res.json(searchByName(req.params.substring));
});

// GET /api/companies/:symbol
router.get("/companies/:symbol", (req, res) => {
  const company = findBySymbol(req.params.symbol);
  if (!company) return res.status(404).json({ error: "Company not found" });
  res.json(company);
});

// POST /api/companies
router.post("/companies", (req, res) => {
  const { symbol, name } = req.body;
  if (!symbol || !name) {
    return res.status(400).json({ error: "symbol and name are required" });
  }
  if (findBySymbol(symbol)) {
    return res.status(409).json({ error: "Symbol already exists" });
  }

  const company = createCompany({
    symbol: String(symbol).toUpperCase(),
    name: String(name),
    sector: req.body.sector || "Other"
  });
  res.status(201).json(company);
});

// PUT /api/companies/:symbol
router.put("/companies/:symbol", (req, res) => {
  const company = updateCompany(req.params.symbol, req.body);
  if (!company) return res.status(404).json({ error: "Company not found" });
  res.json(company);
});

// DELETE /api/companies/:symbol
router.delete("/companies/:symbol", (req, res) => {
  const deleted = deleteCompany(req.params.symbol);
  if (!deleted) return res.status(404).json({ error: "Company not found" });
  res.json({ message: "Company deleted" });
});

module.exports = router;
