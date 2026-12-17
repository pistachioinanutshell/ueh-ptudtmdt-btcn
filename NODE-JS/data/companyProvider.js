const fs = require("fs");
const path = require("path");

const jsonPath = path.join(__dirname, "..", "public", "companies.json");
let companies = [];

function loadCompanies() {
  try {
    companies = JSON.parse(fs.readFileSync(jsonPath, "utf8"));
  } catch (error) {
    console.error("Unable to read companies.json:", error.message);
    companies = [];
  }
}

loadCompanies();

function getAllCompanies() {
  return companies;
}

function findBySymbol(symbol) {
  return companies.find((company) =>
    company.symbol.toLowerCase() === String(symbol).toLowerCase()
  );
}

function searchByName(substring) {
  const keyword = String(substring).toLowerCase();
  return companies.filter((company) =>
    company.name.toLowerCase().includes(keyword)
  );
}

function createCompany(company) {
  companies.push(company);
  return company;
}

function updateCompany(symbol, updates) {
  const company = findBySymbol(symbol);
  if (!company) return null;
  Object.assign(company, updates, { symbol: company.symbol });
  return company;
}

function deleteCompany(symbol) {
  const index = companies.findIndex((company) =>
    company.symbol.toLowerCase() === String(symbol).toLowerCase()
  );
  if (index === -1) return false;
  companies.splice(index, 1);
  return true;
}

module.exports = {
  getAllCompanies,
  findBySymbol,
  searchByName,
  createCompany,
  updateCompany,
  deleteCompany
};
