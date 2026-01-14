-- ============================================
-- Seed Data for FUNewsManagementSystem Database
-- ============================================

USE FUNewsManagementSystem;
GO

-- Clear existing data (in reverse order of dependencies)
DELETE FROM NewsArticles;
DELETE FROM Categories;
DELETE FROM SystemAccounts;
GO

-- ============================================
-- 1. SEED SYSTEM ACCOUNTS (Must be first - NewsArticles depend on these)
-- ============================================
SET IDENTITY_INSERT SystemAccounts ON;

INSERT INTO SystemAccounts (AccountID, AccountName, Email, Role, AccountPassword)
VALUES 
    (1, 'Admin User', 'admin@funews.com', 1, 'admin123'),
    (2, 'Editor User', 'editor@funews.com', 2, 'editor123'),
    (3, 'Writer User', 'writer@funews.com', 3, 'writer123');

SET IDENTITY_INSERT SystemAccounts OFF;
GO

-- ============================================
-- 2. SEED CATEGORIES (Must be second - NewsArticles depend on these)
-- ============================================

-- Temporarily disable FK constraint for self-referencing relationship
ALTER TABLE Categories NOCHECK CONSTRAINT FK_Categories_Categories_ParentCategoryID;
GO

SET IDENTITY_INSERT Categories ON;

-- Insert parent categories first (ParentCategoryID = 0)
INSERT INTO Categories (CategoryID, CategoryName, CategoryDescription, ParentCategoryID, isActive)
VALUES 
    (1, 'Technology', 'Tech news and updates', 0, 1),
    (2, 'Sports', 'Sports news and events', 0, 1),
    (4, 'Entertainment', 'Movies and TV shows', 0, 0),
    (5, 'Business', 'Business and finance news', 0, 1);

-- Insert child categories (ParentCategoryID references parent)
INSERT INTO Categories (CategoryID, CategoryName, CategoryDescription, ParentCategoryID, isActive)
VALUES 
    (3, 'Programming', 'Programming tutorials', 1, 1);

SET IDENTITY_INSERT Categories OFF;
GO

-- Re-enable FK constraint
ALTER TABLE Categories CHECK CONSTRAINT FK_Categories_Categories_ParentCategoryID;
GO

-- ============================================
-- 3. SEED NEWS ARTICLES (Last - depends on Categories and SystemAccounts)
-- ============================================
SET IDENTITY_INSERT NewsArticles ON;

INSERT INTO NewsArticles (NewsArticleID, NewsTitle, HeadLine, CreatedDate, NewsContent, NewsSource, CategoryID, NewsStatus, CreatedById, UpdatedById, ModifiedDate)
VALUES 
    (1, 
     'AI Revolution in 2024', 
     'How AI is transforming the tech industry', 
     '2024-01-15 10:00:00', 
     'Artificial Intelligence continues to evolve with groundbreaking innovations in machine learning, natural language processing, and computer vision.', 
     'TechNews', 
     1, -- Technology category
     1,  -- Active
     1,  -- Created by Admin
     1,  -- Updated by Admin
     '2024-01-20 14:30:00'),
    
    (2, 
     'World Cup 2026 Preparations', 
     'Countries preparing for the biggest sporting event', 
     '2024-02-10 09:00:00', 
     'The 2026 FIFA World Cup preparations are underway with new stadiums and infrastructure being built across host nations.', 
     'SportsTimes', 
     2, -- Sports category
     1,  -- Active
     2,  -- Created by Editor
     2,  -- Updated by Editor
     '2024-02-15 11:00:00'),
    
    (3, 
     'C# 13 Features Released', 
     'New features in the latest C# version', 
     '2024-03-05 08:00:00', 
     'Microsoft announced new C# 13 features including enhanced pattern matching, improved performance, and new syntax improvements.', 
     'DevCorner', 
     3, -- Programming category
     1,  -- Active
     3,  -- Created by Writer
     3,  -- Updated by Writer
     '2024-03-10 16:00:00'),
    
    (4, 
     'Stock Market Reaches New Heights', 
     'Global markets see unprecedented growth', 
     '2024-04-01 07:30:00', 
     'Major stock indices worldwide have reached all-time highs driven by strong corporate earnings and economic recovery.', 
     'BusinessDaily', 
     5, -- Business category
     1,  -- Active
     1,  -- Created by Admin
     2,  -- Updated by Editor
     '2024-04-02 10:00:00'),
    
    (5, 
     'New Streaming Service Launches', 
     'Entertainment industry sees new competitor', 
     '2024-05-01 12:00:00', 
     'A new streaming platform enters the market with exclusive content and competitive pricing.', 
     'EntertainmentWeekly', 
     4, -- Entertainment category (inactive)
     0,  -- Inactive article
     2,  -- Created by Editor
     3,  -- Updated by Writer
     '2024-05-05 15:00:00');

SET IDENTITY_INSERT NewsArticles OFF;
GO

-- ============================================
-- 4. VERIFY DATA
-- ============================================
SELECT 'SystemAccounts' AS TableName, COUNT(*) AS RowCount FROM SystemAccounts
UNION ALL
SELECT 'Categories', COUNT(*) FROM Categories
UNION ALL
SELECT 'NewsArticles', COUNT(*) FROM NewsArticles;
GO

-- Show sample data
SELECT * FROM SystemAccounts;
SELECT * FROM Categories ORDER BY ParentCategoryID, CategoryID;
SELECT NewsArticleID, NewsTitle, CategoryID, CreatedById, NewsStatus FROM NewsArticles;
GO

PRINT 'Seed data inserted successfully!';