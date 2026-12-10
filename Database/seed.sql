/* ============================================================================
   Give-AID — reference content seed (Microsoft SQL Server)
   ----------------------------------------------------------------------------
   Run after schema.sql:

       sqlcmd -S "(localdb)\MSSQLLocalDB" -E -C -d GiveAidDb -i seed.sql

   This script is idempotent: every row is inserted only when it does not exist.
   It seeds roles and public content only. Member accounts, the administrator
   and sample donations are created by the application seeder
   (GiveAid/Data/DbSeeder.cs) because passwords must be hashed by the app.
   ============================================================================ */

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

/* ---------------------------------------------------------------- Roles */
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Admin')
    INSERT INTO dbo.Roles (Name, Description)
    VALUES ('Admin', 'Full access to the administration panel.');

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Name = 'Member')
    INSERT INTO dbo.Roles (Name, Description)
    VALUES ('Member', 'Registered donor and programme participant.');

/* ------------------------------------------------- Programme categories */
IF NOT EXISTS (SELECT 1 FROM dbo.ProgrammeCategories WHERE Name = 'Education Support')
    INSERT INTO dbo.ProgrammeCategories (Name, Description) VALUES
        ('Education Support', 'Scholarships, learning materials and classroom support.');

IF NOT EXISTS (SELECT 1 FROM dbo.ProgrammeCategories WHERE Name = 'Health & Nutrition')
    INSERT INTO dbo.ProgrammeCategories (Name, Description) VALUES
        ('Health & Nutrition', 'Community clinics, nutrition drives and health education.');

IF NOT EXISTS (SELECT 1 FROM dbo.ProgrammeCategories WHERE Name = 'Women Empowerment')
    INSERT INTO dbo.ProgrammeCategories (Name, Description) VALUES
        ('Women Empowerment', 'Skills training, micro-grants and leadership development.');

IF NOT EXISTS (SELECT 1 FROM dbo.ProgrammeCategories WHERE Name = 'Youth Development')
    INSERT INTO dbo.ProgrammeCategories (Name, Description) VALUES
        ('Youth Development', 'Mentorship, digital skills and employability programmes.');

IF NOT EXISTS (SELECT 1 FROM dbo.ProgrammeCategories WHERE Name = 'Disability Inclusion')
    INSERT INTO dbo.ProgrammeCategories (Name, Description) VALUES
        ('Disability Inclusion', 'Assistive devices, inclusive education and livelihood support.');

IF NOT EXISTS (SELECT 1 FROM dbo.ProgrammeCategories WHERE Name = 'Elderly Care')
    INSERT INTO dbo.ProgrammeCategories (Name, Description) VALUES
        ('Elderly Care', 'Home visits, medical support and dignity kits for older people.');

/* --------------------------------------------------------- Causes */
IF NOT EXISTS (SELECT 1 FROM dbo.DonationCauses WHERE Title = 'School Kits for Every Child')
    INSERT INTO dbo.DonationCauses
        (Title, ShortDescription, Description, Category, ImagePath, TargetAmount, RaisedAmount, IsActive, IsFeatured, CreatedAt)
    VALUES
        ('School Kits for Every Child',
         'Provide a full year of books, uniforms and writing materials to children who would otherwise learn empty-handed.',
         'Across the communities we serve, thousands of children begin each school term without exercise books, a uniform or even a pencil. The School Kits for Every Child campaign assembles a complete learning pack — school bag, textbooks, exercise books, uniform, shoes and writing materials — for each child. Teachers report that children who receive a kit attend school more regularly and participate confidently in class. A gift of $35 equips one child for an entire academic year.',
         'Education', '/images/cause-education.jpg', 60000, 0, 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.DonationCauses WHERE Title = 'Safe Motherhood Clinic')
    INSERT INTO dbo.DonationCauses
        (Title, ShortDescription, Description, Category, ImagePath, TargetAmount, RaisedAmount, IsActive, IsFeatured, CreatedAt)
    VALUES
        ('Safe Motherhood Clinic',
         'Fund antenatal care, safe delivery kits and trained birth attendants for rural mothers.',
         'No mother should give birth without a skilled attendant nearby. This campaign equips rural clinics with safe delivery kits, resuscitaires, essential medicines and stipends for trained midwives. It also supports transport vouchers so that women in remote villages can reach a clinic when labour begins. Every $80 covers a complete safe delivery package, including a follow-up postnatal visit for mother and baby.',
         'Women', '/images/cause-women.jpg', 45000, 0, 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.DonationCauses WHERE Title = 'Warm Meals for Older Neighbours')
    INSERT INTO dbo.DonationCauses
        (Title, ShortDescription, Description, Category, ImagePath, TargetAmount, RaisedAmount, IsActive, IsFeatured, CreatedAt)
    VALUES
        ('Warm Meals for Older Neighbours',
         'Weekly nutritious food parcels and home visits for isolated elderly people.',
         'Many older people in our communities live alone on tiny pensions. Our volunteers deliver a weekly parcel of rice, beans, cooking oil, fresh vegetables and protein, spend time with each elder and check on their medication. The programme also funds reading glasses and basic mobility aids. A monthly gift of $20 keeps one elder nourished and connected.',
         'Elderly', '/images/cause-elderly.jpg', 30000, 0, 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.DonationCauses WHERE Title = 'Wheels of Independence')
    INSERT INTO dbo.DonationCauses
        (Title, ShortDescription, Description, Category, ImagePath, TargetAmount, RaisedAmount, IsActive, IsFeatured, CreatedAt)
    VALUES
        ('Wheels of Independence',
         'Provide wheelchairs, prosthetics and assistive devices to people living with disabilities.',
         'An appropriate wheelchair or prosthetic can turn isolation into participation. Working with physiotherapists and local workshops, we assess each applicant, provide a fitted device, and follow up with mobility training. The campaign also retrofits two community learning centres with ramps and accessible sanitation. $120 provides a durable wheelchair; $250 supports a prosthetic fitting and rehabilitation sessions.',
         'Disabled', '/images/cause-disability.jpg', 40000, 0, 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.DonationCauses WHERE Title = 'Girls in STEM Scholarships')
    INSERT INTO dbo.DonationCauses
        (Title, ShortDescription, Description, Category, ImagePath, TargetAmount, RaisedAmount, IsActive, IsFeatured, CreatedAt)
    VALUES
        ('Girls in STEM Scholarships',
         'Scholarships, science kits and mentoring for girls pursuing science and technology.',
         'Girls drop out of science subjects at alarming rates, not for lack of ability but for lack of support. This scholarship covers school fees, a science kit, exam registration and monthly mentoring from women working in engineering, health and technology. Scholars also attend an annual residential STEM camp. $300 sponsors one girl for a full academic year.',
         'Children', '/images/cause-children.jpg', 75000, 0, 1, 0, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.DonationCauses WHERE Title = 'Youth Digital Skills Hub')
    INSERT INTO dbo.DonationCauses
        (Title, ShortDescription, Description, Category, ImagePath, TargetAmount, RaisedAmount, IsActive, IsFeatured, CreatedAt)
    VALUES
        ('Youth Digital Skills Hub',
         'Equip a community hub with computers and train unemployed youth in digital skills.',
         'The Youth Digital Skills Hub gives unemployed young people a route into dignified work. Funding provides refurbished laptops, reliable internet, a trainer and a twelve-week curriculum covering digital literacy, spreadsheets, web basics and freelancing. Graduates receive a starter data bundle and job-placement support. $150 covers one student''s full training cycle.',
         'Youth', '/images/cause-youth.jpg', 50000, 0, 1, 0, SYSUTCDATETIME());

/* ------------------------------------------------------------- NGOs */
IF NOT EXISTS (SELECT 1 FROM dbo.Ngos WHERE Name = 'Hope Rising Foundation')
    INSERT INTO dbo.Ngos (Name, Description, Email, Phone, Address, WebsiteUrl, IsActive, CreatedAt) VALUES
        ('Hope Rising Foundation',
         'A community-based organisation working in education and child protection across Punjab since 2009. Hope Rising runs after-school learning centres and trains community teachers.',
         'contact@hoperising.org', '+92 21 3575 0011', '14-C, PECHS Block 6, Karachi', 'https://www.hoperising.example.org', 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Ngos WHERE Name = 'Ubuntu Care Network')
    INSERT INTO dbo.Ngos (Name, Description, Email, Phone, Address, WebsiteUrl, IsActive, CreatedAt) VALUES
        ('Ubuntu Care Network',
         'Ubuntu Care Network delivers home-based care for older people and people living with disabilities, with a network of 240 trained volunteers.',
         'hello@ubuntucare.org', '+92 91 555 0118', 'University Road, Peshawar', 'https://www.ubuntucare.example.org', 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Ngos WHERE Name = 'Bright Futures Collective')
    INSERT INTO dbo.Ngos (Name, Description, Email, Phone, Address, WebsiteUrl, IsActive, CreatedAt) VALUES
        ('Bright Futures Collective',
         'Bright Futures Collective focuses on girls'' education, STEM mentoring and youth employability programmes across Pakistan.',
         'info@brightfutures.org', '+92 51 555 4488', 'F-8 Markaz, Islamabad', 'https://www.brightfutures.example.org', 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Ngos WHERE Name = 'Green Shield Health Trust')
    INSERT INTO dbo.Ngos (Name, Description, Email, Phone, Address, WebsiteUrl, IsActive, CreatedAt) VALUES
        ('Green Shield Health Trust',
         'Green Shield Health Trust strengthens rural clinics, trains community health workers and runs mobile outreach for maternal health.',
         'programmes@greenshield.org', '+92 61 555 0990', 'Bosan Road, Multan', 'https://www.greenshield.example.org', 1, SYSUTCDATETIME());

/* --------------------------------------------------------- Partners */
IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE Name = 'Civic Trust Bank')
    INSERT INTO dbo.Partners (Name, Description, WebsiteUrl, IsActive, DisplayOrder, CreatedAt) VALUES
        ('Civic Trust Bank', 'Provides pro-bono financial administration and matches staff donations to Give-AID campaigns.', 'https://www.civictrust.example.org', 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE Name = 'MedBridge Logistics')
    INSERT INTO dbo.Partners (Name, Description, WebsiteUrl, IsActive, DisplayOrder, CreatedAt) VALUES
        ('MedBridge Logistics', 'Moves medical supplies and relief items to our programme sites free of charge.', 'https://www.medbridge.example.org', 1, 2, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE Name = 'Northwind University')
    INSERT INTO dbo.Partners (Name, Description, WebsiteUrl, IsActive, DisplayOrder, CreatedAt) VALUES
        ('Northwind University', 'Supplies research, volunteer tutors and evaluation support for learning programmes.', 'https://www.northwind.example.org', 1, 3, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE Name = 'Lumen Media Group')
    INSERT INTO dbo.Partners (Name, Description, WebsiteUrl, IsActive, DisplayOrder, CreatedAt) VALUES
        ('Lumen Media Group', 'Amplifies our campaigns and produces community awareness broadcasts.', 'https://www.lumenmedia.example.org', 1, 4, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.Partners WHERE Name = 'Sahara Water Co.')
    INSERT INTO dbo.Partners (Name, Description, WebsiteUrl, IsActive, DisplayOrder, CreatedAt) VALUES
        ('Sahara Water Co.', 'Funds clean water points at the schools and clinics we support.', 'https://www.saharawater.example.org', 1, 5, SYSUTCDATETIME());

/* ------------------------------------------------------- Programmes */
IF NOT EXISTS (SELECT 1 FROM dbo.Programmes WHERE Title = 'After-School Learning Centres')
    INSERT INTO dbo.Programmes (Title, Description, CategoryId, NgoId, StartDate, EndDate, Location, ImagePath, Status, CreatedAt)
    SELECT 'After-School Learning Centres',
           'Daily after-school tuition, homework support and a hot snack for 320 primary school pupils in six community centres. The programme employs 14 trained tutors and runs a reading club every Saturday.',
           c.Id, n.Id, DATEADD(month, -2, SYSUTCDATETIME()), DATEADD(month, 10, SYSUTCDATETIME()),
           'Karachi, Pakistan', '/images/cause-education.jpg', 'Ongoing', SYSUTCDATETIME()
    FROM dbo.ProgrammeCategories c, dbo.Ngos n
    WHERE c.Name = 'Education Support' AND n.Name = 'Hope Rising Foundation';

IF NOT EXISTS (SELECT 1 FROM dbo.Programmes WHERE Title = 'Mobile Maternal Health Outreach')
    INSERT INTO dbo.Programmes (Title, Description, CategoryId, NgoId, StartDate, EndDate, Location, ImagePath, Status, CreatedAt)
    SELECT 'Mobile Maternal Health Outreach',
           'A mobile clinic visits eight rural communities each month, providing antenatal checks, safe delivery kits and immunisation for mothers and newborns.',
           c.Id, n.Id, DATEADD(month, -4, SYSUTCDATETIME()), DATEADD(month, 8, SYSUTCDATETIME()),
           'Rahim Yar Khan, Punjab', '/images/cause-women.jpg', 'Ongoing', SYSUTCDATETIME()
    FROM dbo.ProgrammeCategories c, dbo.Ngos n
    WHERE c.Name = 'Health & Nutrition' AND n.Name = 'Green Shield Health Trust';

IF NOT EXISTS (SELECT 1 FROM dbo.Programmes WHERE Title = 'Women''s Tailoring Cooperative')
    INSERT INTO dbo.Programmes (Title, Description, CategoryId, NgoId, StartDate, EndDate, Location, ImagePath, Status, CreatedAt)
    SELECT 'Women''s Tailoring Cooperative',
           'A twelve-week tailoring and business course for 40 women, followed by a start-up grant and access to a shared workshop. Graduates produce school uniforms for our education programme.',
           c.Id, n.Id, DATEADD(month, 1, SYSUTCDATETIME()), DATEADD(month, 7, SYSUTCDATETIME()),
           'Islamabad, Pakistan', '/images/cause-women.jpg', 'Upcoming', SYSUTCDATETIME()
    FROM dbo.ProgrammeCategories c, dbo.Ngos n
    WHERE c.Name = 'Women Empowerment' AND n.Name = 'Bright Futures Collective';

IF NOT EXISTS (SELECT 1 FROM dbo.Programmes WHERE Title = 'Digital Skills for Employment')
    INSERT INTO dbo.Programmes (Title, Description, CategoryId, NgoId, StartDate, EndDate, Location, ImagePath, Status, CreatedAt)
    SELECT 'Digital Skills for Employment',
           'A twelve-week digital literacy and freelancing course for 60 unemployed young people, with laptops, internet access and job placement coaching.',
           c.Id, n.Id, DATEADD(month, -1, SYSUTCDATETIME()), DATEADD(month, 5, SYSUTCDATETIME()),
           'Karachi, Pakistan', '/images/cause-youth.jpg', 'Ongoing', SYSUTCDATETIME()
    FROM dbo.ProgrammeCategories c, dbo.Ngos n
    WHERE c.Name = 'Youth Development' AND n.Name = 'Bright Futures Collective';

IF NOT EXISTS (SELECT 1 FROM dbo.Programmes WHERE Title = 'Inclusive Learning Laboratories')
    INSERT INTO dbo.Programmes (Title, Description, CategoryId, NgoId, StartDate, EndDate, Location, ImagePath, Status, CreatedAt)
    SELECT 'Inclusive Learning Laboratories',
           'Assessment, assistive devices and teacher training so that 120 children with disabilities can learn in mainstream classrooms.',
           c.Id, n.Id, DATEADD(month, -6, SYSUTCDATETIME()), DATEADD(month, 2, SYSUTCDATETIME()),
           'Multan, Pakistan', '/images/cause-disability.jpg', 'Ongoing', SYSUTCDATETIME()
    FROM dbo.ProgrammeCategories c, dbo.Ngos n
    WHERE c.Name = 'Disability Inclusion' AND n.Name = 'Hope Rising Foundation';

IF NOT EXISTS (SELECT 1 FROM dbo.Programmes WHERE Title = 'Elderly Home Care Visits')
    INSERT INTO dbo.Programmes (Title, Description, CategoryId, NgoId, StartDate, EndDate, Location, ImagePath, Status, CreatedAt)
    SELECT 'Elderly Home Care Visits',
           'Weekly home visits, medication checks, nutritious food parcels and companionship for 150 isolated older people across four districts.',
           c.Id, n.Id, DATEADD(month, -9, SYSUTCDATETIME()), DATEADD(month, -1, SYSUTCDATETIME()),
           'Peshawar, Pakistan', '/images/cause-elderly.jpg', 'Completed', SYSUTCDATETIME()
    FROM dbo.ProgrammeCategories c, dbo.Ngos n
    WHERE c.Name = 'Elderly Care' AND n.Name = 'Ubuntu Care Network';

/* -------------------------------------------------- About sections */
IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Who We Are')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Who We Are', 'A community-first humanitarian organisation',
         'Give-AID is a non-profit organisation that connects compassionate donors with locally led programmes for children, women, youth, people living with disabilities and older people. We work through vetted community organisations so that every programme is designed and delivered by the people who know their neighbourhoods best.',
         'heart', 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Our Mission')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Our Mission', 'Turning generosity into lasting change',
         'Our mission is to channel resources transparently into education, health, dignity and livelihoods, so that every person we reach can build a safer and more independent future. We publish what we fund, measure what we deliver and report honestly on what still needs work.',
         'target', 2, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Our Vision')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Our Vision', 'A world where no one is left behind',
         'We envision resilient communities in which every child learns, every woman gives birth safely, every young person has a route to work and every older person and person with a disability lives with dignity and support.',
         'eye', 3, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Our Core Values')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Our Core Values', 'The principles that guide every decision',
         'Integrity: we account for every donation. Dignity: we treat every person as a partner, never a statistic. Local leadership: programmes are designed with the communities they serve. Transparency: our finances, progress and setbacks are reported openly. Collaboration: we work through trusted local organisations rather than duplicating their efforts.',
         'shield', 4, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Our Story')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Our Story', 'From a volunteer food drive to a regional network',
         'Give-AID began in 2016 as a weekend food drive run by a handful of volunteers. Demand from neighbouring communities grew, and we realised that long-term partnerships with local organisations would achieve more than one-off distributions. Today Give-AID supports education, maternal health, disability inclusion, youth employment and elderly care programmes across all four provinces of Pakistan.',
         'book', 5, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Our Team')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Our Team', 'Staff, volunteers and local partners',
         'Our small programme team is supported by more than 300 volunteers and by the leadership of our partner organisations. A board of trustees provides independent oversight of strategy, safeguarding and finance. Every programme has a named local lead who reports quarterly on delivery and community feedback.',
         'users', 6, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.AboutSections WHERE Title = 'Our Impact')
    INSERT INTO dbo.AboutSections (Title, Subtitle, Content, Icon, DisplayOrder, IsActive, CreatedAt) VALUES
        ('Our Impact', 'What your support has achieved',
         'Since 2016 we have equipped more than 4,200 children with school kits, supported over 1,100 safe births, fitted 380 mobility and assistive devices, trained 640 women and young people in income-generating skills and delivered more than 9,000 nutritious food parcels to older people. Independent audits are published annually.',
         'chart', 7, 1, SYSUTCDATETIME());

/* ------------------------------------------------------ Gallery */
IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'First day of the school kit distribution')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('First day of the school kit distribution', 'Children in Karachi receiving their learning packs at the start of term.', '/images/cause-education.jpg', 'Education', 1, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'Tailoring cooperative graduation')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('Tailoring cooperative graduation', 'Forty women graduate from the twelve-week tailoring course in Islamabad.', '/images/cause-women.jpg', 'Women', 2, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'Home visit in Lyari')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('Home visit in Lyari', 'Volunteers deliver a monthly food parcel and spend time with elders.', '/images/cause-elderly.jpg', 'Elderly', 3, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'Mobility assessment day')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('Mobility assessment day', 'A physiotherapist fits a wheelchair for a young participant.', '/images/cause-disability.jpg', 'Disability', 4, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'Community outreach market')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('Community outreach market', 'Food parcels and hygiene kits reach 400 families in one day.', '/images/gallery-outreach.jpg', 'Community', 5, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'STEM mentoring session')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('STEM mentoring session', 'Girls in the scholarship programme meet women engineers.', '/images/hero-children.jpg', 'Children', 6, 1, SYSUTCDATETIME());

IF NOT EXISTS (SELECT 1 FROM dbo.GalleryItems WHERE Title = 'Digital hub opening')
    INSERT INTO dbo.GalleryItems (Title, Caption, ImagePath, Category, DisplayOrder, IsPublished, CreatedAt) VALUES
        ('Digital hub opening', 'The first cohort begins training at the youth digital skills hub.', '/images/cause-youth.jpg', 'Youth', 7, 1, SYSUTCDATETIME());

COMMIT TRANSACTION;

PRINT 'Give-AID reference seed completed. Start the application to create the administrator, demo members and donations.';
