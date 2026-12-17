const { createClient } = require("@supabase/supabase-js");

const url = process.env.SUPABASE_URL;
const key = process.env.SUPABASE_PUBLISHABLE_KEY;

const isConfigured = Boolean(url && key);

const supabase = isConfigured
  ? createClient(url, key, {
      auth: {
        persistSession: false,
        autoRefreshToken: false
      }
    })
  : null;

module.exports = { supabase, isConfigured };
