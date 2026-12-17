-- Chay trong Supabase Dashboard > SQL Editor
create table if not exists public.companies (
  symbol text primary key,
  name text not null,
  sector text not null default 'Other',
  created_at timestamptz not null default now()
);

alter table public.companies enable row level security;

-- CHI DUNG CHO BUOI HOC/DEMO: cho phep truy cap cong khai CRUD.
-- Khong dung policy mo nay cho du lieu that/production.
drop policy if exists "Class demo: public read companies" on public.companies;
drop policy if exists "Class demo: public insert companies" on public.companies;
drop policy if exists "Class demo: public update companies" on public.companies;
drop policy if exists "Class demo: public delete companies" on public.companies;

create policy "Class demo: public read companies"
on public.companies for select to anon using (true);

create policy "Class demo: public insert companies"
on public.companies for insert to anon with check (true);

create policy "Class demo: public update companies"
on public.companies for update to anon using (true) with check (true);

create policy "Class demo: public delete companies"
on public.companies for delete to anon using (true);

grant select, insert, update, delete on public.companies to anon;
