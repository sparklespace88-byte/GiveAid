using GiveAid.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Data;

// Fills the database with roles, the first administrator, demo members and sample content.
// It only runs when there are no users yet, so restarts do not duplicate anything.
public class DbSeeder
{
    private readonly GiveAidDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        GiveAidDbContext db,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        IWebHostEnvironment environment,
        ILogger<DbSeeder> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _environment = environment;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        await EnsureRolesAsync();

        if (await _db.Users.AnyAsync())
        {
            _logger.LogInformation("Give-AID database already contains users; seeding skipped.");
            return;
        }

        var admin = await EnsureAdministratorAsync();

        var now = DateTime.UtcNow;
        var memberRole = await _db.Roles.SingleAsync(r => r.Name == Roles.Member);
        var demoPassword = _configuration["Seed:DemoMemberPassword"] ?? "Member@12345";

        var members = new List<User>
        {
            NewMember("Amara Okafor", "amara.okafor@example.com", "+92 300 555 0142", "12-A, Gulshan-e-Iqbal, Karachi", memberRole.Id, demoPassword, now.AddDays(-94)),
            NewMember("Daniel Mensah", "daniel.mensah@example.com", "+92 51 555 8811", "8-B, F-7 Markaz, Islamabad", memberRole.Id, demoPassword, now.AddDays(-61)),
            NewMember("Fatima Bello", "fatima.bello@example.com", "+92 42 555 7733", "45-B, Satellite Town, Rawalpindi", memberRole.Id, demoPassword, now.AddDays(-28)),
            NewMember("Grace Achieng", "grace.achieng@example.com", "+92 21 555 0310", "House 5, Block 6, Clifton, Karachi", memberRole.Id, demoPassword, now.AddDays(-9))
        };

        _db.Users.AddRange(members);
        await _db.SaveChangesAsync();

        var categories = new List<ProgrammeCategory>
        {
            new() { Name = "Education Support", Description = "Scholarships, learning materials and classroom support." },
            new() { Name = "Health & Nutrition", Description = "Community clinics, nutrition drives and health education." },
            new() { Name = "Women Empowerment", Description = "Skills training, micro-grants and leadership development." },
            new() { Name = "Youth Development", Description = "Mentorship, digital skills and employability programmes." },
            new() { Name = "Disability Inclusion", Description = "Assistive devices, inclusive education and livelihood support." },
            new() { Name = "Elderly Care", Description = "Home visits, medical support and dignity kits for older people." }
        };
        _db.ProgrammeCategories.AddRange(categories);
        await _db.SaveChangesAsync();

        var causes = new List<DonationCause>
        {
            new()
            {
                Title = "School Kits for Every Child",
                Category = CauseCategories.Education,
                ShortDescription = "Provide a full year of books, uniforms and writing materials to children who would otherwise learn empty-handed.",
                Description = "Across the communities we serve, thousands of children begin each school term without exercise books, a uniform or even a pencil. The School Kits for Every Child campaign assembles a complete learning pack — school bag, textbooks, exercise books, uniform, shoes and writing materials — for each child. Teachers report that children who receive a kit attend school more regularly and participate confidently in class. A gift of $35 equips one child for an entire academic year.",
                ImagePath = "/images/cause-education.jpg",
                TargetAmount = 60000m,
                IsFeatured = true
            },
            new()
            {
                Title = "Safe Motherhood Clinic",
                Category = CauseCategories.Women,
                ShortDescription = "Fund antenatal care, safe delivery kits and trained birth attendants for rural mothers.",
                Description = "No mother should give birth without a skilled attendant nearby. This campaign equips rural clinics with safe delivery kits, resuscitaires, essential medicines and stipends for trained midwives. It also supports transport vouchers so that women in remote villages can reach a clinic when labour begins. Every $80 covers a complete safe delivery package, including a follow-up postnatal visit for mother and baby.",
                ImagePath = "/images/cause-women.jpg",
                TargetAmount = 45000m,
                IsFeatured = true
            },
            new()
            {
                Title = "Warm Meals for Older Neighbours",
                Category = CauseCategories.Elderly,
                ShortDescription = "Weekly nutritious food parcels and home visits for isolated elderly people.",
                Description = "Many older people in our communities live alone on tiny pensions. Our volunteers deliver a weekly parcel of rice, beans, cooking oil, fresh vegetables and protein, spend time with each elder and check on their medication. The programme also funds reading glasses and basic mobility aids. A monthly gift of $20 keeps one elder nourished and connected.",
                ImagePath = "/images/cause-elderly.jpg",
                TargetAmount = 30000m,
                IsFeatured = true
            },
            new()
            {
                Title = "Wheels of Independence",
                Category = CauseCategories.Disabled,
                ShortDescription = "Provide wheelchairs, prosthetics and assistive devices to people living with disabilities.",
                Description = "An appropriate wheelchair or prosthetic can turn isolation into participation. Working with physiotherapists and local workshops, we assess each applicant, provide a fitted device, and follow up with mobility training. The campaign also retrofits two community learning centres with ramps and accessible sanitation. $120 provides a durable wheelchair; $250 supports a prosthetic fitting and rehabilitation sessions.",
                ImagePath = "/images/cause-disability.jpg",
                TargetAmount = 40000m,
                IsFeatured = true
            },
            new()
            {
                Title = "Girls in STEM Scholarships",
                Category = CauseCategories.Children,
                ShortDescription = "Scholarships, science kits and mentoring for girls pursuing science and technology.",
                Description = "Girls drop out of science subjects at alarming rates, not for lack of ability but for lack of support. This scholarship covers school fees, a science kit, exam registration and monthly mentoring from women working in engineering, health and technology. Scholars also attend an annual residential STEM camp. $300 sponsors one girl for a full academic year.",
                ImagePath = "/images/cause-children.jpg",
                TargetAmount = 75000m
            },
            new()
            {
                Title = "Youth Digital Skills Hub",
                Category = CauseCategories.Youth,
                ShortDescription = "Equip a community hub with computers and train unemployed youth in digital skills.",
                Description = "The Youth Digital Skills Hub gives unemployed young people a route into dignified work. Funding provides refurbished laptops, reliable internet, a trainer and a twelve-week curriculum covering digital literacy, spreadsheets, web basics and freelancing. Graduates receive a starter data bundle and job-placement support. $150 covers one student's full training cycle.",
                ImagePath = "/images/cause-youth.jpg",
                TargetAmount = 50000m
            }
        };
        _db.DonationCauses.AddRange(causes);
        await _db.SaveChangesAsync();

        var ngos = new List<Ngo>
        {
            new()
            {
                Name = "Hope Rising Foundation",
                Description = "A community-based organisation working in education and child protection across Punjab since 2009. Hope Rising runs after-school learning centres and trains community teachers.",
                Email = "contact@hoperising.org", Phone = "+92 21 3575 0011",
                Address = "14-C, PECHS Block 6, Karachi", WebsiteUrl = "https://www.hoperising.example.org", IsActive = true
            },
            new()
            {
                Name = "Ubuntu Care Network",
                Description = "Ubuntu Care Network delivers home-based care for older people and people living with disabilities, with a network of 240 trained volunteers.",
                Email = "hello@ubuntucare.org", Phone = "+92 91 555 0118",
                Address = "University Road, Peshawar", WebsiteUrl = "https://www.ubuntucare.example.org", IsActive = true
            },
            new()
            {
                Name = "Bright Futures Collective",
                Description = "Bright Futures Collective focuses on girls' education, STEM mentoring and youth employability programmes across Pakistan.",
                Email = "info@brightfutures.org", Phone = "+92 51 555 4488",
                Address = "F-8 Markaz, Islamabad", WebsiteUrl = "https://www.brightfutures.example.org", IsActive = true
            },
            new()
            {
                Name = "Green Shield Health Trust",
                Description = "Green Shield Health Trust strengthens rural clinics, trains community health workers and runs mobile outreach for maternal health.",
                Email = "programmes@greenshield.org", Phone = "+92 61 555 0990",
                Address = "Bosan Road, Multan", WebsiteUrl = "https://www.greenshield.example.org", IsActive = true
            }
        };
        _db.Ngos.AddRange(ngos);
        await _db.SaveChangesAsync();

        var partners = new List<Partner>
        {
            new() { Name = "Civic Trust Bank", Description = "Provides pro-bono financial administration and matches staff donations to Give-AID campaigns.", WebsiteUrl = "https://www.civictrust.example.org", DisplayOrder = 1 },
            new() { Name = "MedBridge Logistics", Description = "Moves medical supplies and relief items to our programme sites free of charge.", WebsiteUrl = "https://www.medbridge.example.org", DisplayOrder = 2 },
            new() { Name = "Northwind University", Description = "Supplies research, volunteer tutors and evaluation support for learning programmes.", WebsiteUrl = "https://www.northwind.example.org", DisplayOrder = 3 },
            new() { Name = "Lumen Media Group", Description = "Amplifies our campaigns and produces community awareness broadcasts.", WebsiteUrl = "https://www.lumenmedia.example.org", DisplayOrder = 4 },
            new() { Name = "Sahara Water Co.", Description = "Funds clean water points at the schools and clinics we support.", WebsiteUrl = "https://www.saharawater.example.org", DisplayOrder = 5 }
        };
        _db.Partners.AddRange(partners);
        await _db.SaveChangesAsync();

        var programmes = new List<Programme>
        {
            new()
            {
                Title = "After-School Learning Centres",
                Description = "Daily after-school tuition, homework support and a hot snack for 320 primary school pupils in six community centres. The programme employs 14 trained tutors and runs a reading club every Saturday.",
                CategoryId = categories[0].Id, NgoId = ngos[0].Id, Location = "Karachi, Pakistan",
                StartDate = now.AddMonths(-2), EndDate = now.AddMonths(10), Status = ProgrammeStatuses.Ongoing,
                ImagePath = "/images/cause-education.jpg"
            },
            new()
            {
                Title = "Mobile Maternal Health Outreach",
                Description = "A mobile clinic visits eight rural communities each month, providing antenatal checks, safe delivery kits and immunisation for mothers and newborns.",
                CategoryId = categories[1].Id, NgoId = ngos[3].Id, Location = "Rahim Yar Khan, Punjab",
                StartDate = now.AddMonths(-4), EndDate = now.AddMonths(8), Status = ProgrammeStatuses.Ongoing,
                ImagePath = "/images/cause-women.jpg"
            },
            new()
            {
                Title = "Women's Tailoring Cooperative",
                Description = "A twelve-week tailoring and business course for 40 women, followed by a start-up grant and access to a shared workshop. Graduates produce school uniforms for our education programme.",
                CategoryId = categories[2].Id, NgoId = ngos[2].Id, Location = "Islamabad, Pakistan",
                StartDate = now.AddMonths(1), EndDate = now.AddMonths(7), Status = ProgrammeStatuses.Upcoming,
                ImagePath = "/images/cause-women.jpg"
            },
            new()
            {
                Title = "Digital Skills for Employment",
                Description = "A twelve-week digital literacy and freelancing course for 60 unemployed young people, with laptops, internet access and job placement coaching.",
                CategoryId = categories[3].Id, NgoId = ngos[2].Id, Location = "Karachi, Pakistan",
                StartDate = now.AddMonths(-1), EndDate = now.AddMonths(5), Status = ProgrammeStatuses.Ongoing,
                ImagePath = "/images/cause-youth.jpg"
            },
            new()
            {
                Title = "Inclusive Learning Laboratories",
                Description = "Assessment, assistive devices and teacher training so that 120 children with disabilities can learn in mainstream classrooms.",
                CategoryId = categories[4].Id, NgoId = ngos[0].Id, Location = "Multan, Pakistan",
                StartDate = now.AddMonths(-6), EndDate = now.AddMonths(2), Status = ProgrammeStatuses.Ongoing,
                ImagePath = "/images/cause-disability.jpg"
            },
            new()
            {
                Title = "Elderly Home Care Visits",
                Description = "Weekly home visits, medication checks, nutritious food parcels and companionship for 150 isolated older people across four districts.",
                CategoryId = categories[5].Id, NgoId = ngos[1].Id, Location = "Peshawar, Pakistan",
                StartDate = now.AddMonths(-9), EndDate = now.AddMonths(-1), Status = ProgrammeStatuses.Completed,
                ImagePath = "/images/cause-elderly.jpg"
            }
        };
        _db.Programmes.AddRange(programmes);
        await _db.SaveChangesAsync();

        var gallery = new List<GalleryItem>
        {
            new() { Title = "First day of the school kit distribution", Caption = "Children in Karachi receiving their learning packs at the start of term.", ImagePath = "/images/cause-education.jpg", Category = "Education", DisplayOrder = 1 },
            new() { Title = "Tailoring cooperative graduation", Caption = "Forty women graduate from the twelve-week tailoring course in Islamabad.", ImagePath = "/images/cause-women.jpg", Category = "Women", DisplayOrder = 2 },
            new() { Title = "Home visit in Lyari", Caption = "Volunteers deliver a monthly food parcel and spend time with elders.", ImagePath = "/images/cause-elderly.jpg", Category = "Elderly", DisplayOrder = 3 },
            new() { Title = "Mobility assessment day", Caption = "A physiotherapist fits a wheelchair for a young participant.", ImagePath = "/images/cause-disability.jpg", Category = "Disability", DisplayOrder = 4 },
            new() { Title = "Community outreach market", Caption = "Food parcels and hygiene kits reach 400 families in one day.", ImagePath = "/images/gallery-outreach.jpg", Category = "Community", DisplayOrder = 5 },
            new() { Title = "STEM mentoring session", Caption = "Girls in the scholarship programme meet women engineers.", ImagePath = "/images/hero-children.jpg", Category = "Children", DisplayOrder = 6 },
            new() { Title = "Digital hub opening", Caption = "The first cohort begins training at the youth digital skills hub.", ImagePath = "/images/cause-youth.jpg", Category = "Youth", DisplayOrder = 7 }
        };
        _db.GalleryItems.AddRange(gallery);

        var about = new List<AboutSection>
        {
            new() { Title = "Who We Are", Subtitle = "A community-first humanitarian organisation", Icon = "heart", DisplayOrder = 1, Content = "Give-AID is a non-profit organisation that connects compassionate donors with locally led programmes for children, women, youth, people living with disabilities and older people. We work through vetted community organisations so that every programme is designed and delivered by the people who know their neighbourhoods best." },
            new() { Title = "Our Mission", Subtitle = "Turning generosity into lasting change", Icon = "target", DisplayOrder = 2, Content = "Our mission is to channel resources transparently into education, health, dignity and livelihoods, so that every person we reach can build a safer and more independent future. We publish what we fund, measure what we deliver and report honestly on what still needs work." },
            new() { Title = "Our Vision", Subtitle = "A world where no one is left behind", Icon = "eye", DisplayOrder = 3, Content = "We envision resilient communities in which every child learns, every woman gives birth safely, every young person has a route to work and every older person and person with a disability lives with dignity and support." },
            new() { Title = "Our Core Values", Subtitle = "The principles that guide every decision", Icon = "shield", DisplayOrder = 4, Content = "Integrity: we account for every donation. Dignity: we treat every person as a partner, never a statistic. Local leadership: programmes are designed with the communities they serve. Transparency: our finances, progress and setbacks are reported openly. Collaboration: we work through trusted local organisations rather than duplicating their efforts." },
            new() { Title = "Our Story", Subtitle = "From a volunteer food drive to a regional network", Icon = "book", DisplayOrder = 5, Content = "Give-AID began in 2016 as a weekend food drive run by a handful of volunteers. Demand from neighbouring communities grew, and we realised that long-term partnerships with local organisations would achieve more than one-off distributions. Today Give-AID supports education, maternal health, disability inclusion, youth employment and elderly care programmes across all four provinces of Pakistan." },
            new() { Title = "Our Team", Subtitle = "Staff, volunteers and local partners", Icon = "users", DisplayOrder = 6, Content = "Our small programme team is supported by more than 300 volunteers and by the leadership of our partner organisations. A board of trustees provides independent oversight of strategy, safeguarding and finance. Every programme has a named local lead who reports quarterly on delivery and community feedback." },
            new() { Title = "Our Impact", Subtitle = "What your support has achieved", Icon = "chart", DisplayOrder = 7, Content = "Since 2016 we have equipped more than 4,200 children with school kits, supported over 1,100 safe births, fitted 380 mobility and assistive devices, trained 640 women and young people in income-generating skills and delivered more than 9,000 nutritious food parcels to older people. Independent audits are published annually." }
        };
        _db.AboutSections.AddRange(about);
        await _db.SaveChangesAsync();

        // Seeded donation records give the dashboards real data to aggregate.
        var donationSpecs = new (int CauseIndex, int MemberIndex, decimal Amount, int DaysAgo, string Status, string Message)[]
        {
            (0, 0, 120m, 150, DonationStatuses.Succeeded, "For the children of Karachi. Keep going!"),
            (1, 1, 200m, 138, DonationStatuses.Succeeded, "In memory of my mother."),
            (2, 2, 75m, 121, DonationStatuses.Succeeded, "A small contribution for the elders."),
            (3, 3, 250m, 104, DonationStatuses.Succeeded, null!),
            (0, 1, 50m, 92, DonationStatuses.Succeeded, "Happy to support education."),
            (4, 0, 300m, 78, DonationStatuses.Succeeded, "Sponsoring a girl in STEM."),
            (5, 2, 150m, 66, DonationStatuses.Succeeded, null!),
            (1, 3, 80m, 54, DonationStatuses.Failed, "Test decline in the demo gateway."),
            (0, 2, 60m, 47, DonationStatuses.Succeeded, "Monthly donation."),
            (2, 0, 40m, 33, DonationStatuses.Succeeded, null!),
            (3, 1, 100m, 21, DonationStatuses.Succeeded, "Wheels of independence!"),
            (4, 3, 85m, 12, DonationStatuses.Succeeded, "With love from Karachi."),
            (5, 0, 200m, 6, DonationStatuses.Succeeded, "Digital skills change lives."),
            (1, 2, 45m, 2, DonationStatuses.Succeeded, null!)
        };

        var seededDonations = new List<Donation>();
        foreach (var spec in donationSpecs)
        {
            var member = members[spec.MemberIndex];
            var cause = causes[spec.CauseIndex];
            var created = now.AddDays(-spec.DaysAgo);
            var donation = new Donation
            {
                CauseId = cause.Id,
                UserId = member.Id,
                DonorName = member.FullName,
                DonorEmail = member.Email,
                Amount = spec.Amount,
                Message = spec.Message,
                Status = spec.Status,
                Reference = $"GA-{created:yyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
                CreatedAt = created,
                UpdatedAt = created
            };
            donation.Transaction = new DonationTransaction
            {
                ProviderReference = $"DEMO-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}",
                Status = spec.Status,
                ProcessedAt = created,
                FailureReason = spec.Status == DonationStatuses.Failed
                    ? "The simulated payment gateway declined this transaction (test decline)."
                    : null
            };
            seededDonations.Add(donation);
        }
        _db.Donations.AddRange(seededDonations);
        await _db.SaveChangesAsync();

        foreach (var cause in causes)
        {
            cause.RaisedAmount = seededDonations
                .Where(d => d.CauseId == cause.Id && d.Status == DonationStatuses.Succeeded)
                .Sum(d => d.Amount);
        }

        _db.ProgrammeInterests.AddRange(
            new ProgrammeInterest { ProgrammeId = programmes[0].Id, UserId = members[0].Id, Message = "I would like to volunteer as a reading tutor.", Status = InterestStatuses.Confirmed, CreatedAt = now.AddDays(-40) },
            new ProgrammeInterest { ProgrammeId = programmes[3].Id, UserId = members[1].Id, Message = "Please share the class schedule.", Status = InterestStatuses.Pending, CreatedAt = now.AddDays(-18) },
            new ProgrammeInterest { ProgrammeId = programmes[1].Id, UserId = members[2].Id, Status = InterestStatuses.Pending, CreatedAt = now.AddDays(-7) }
        );

        var queryOne = new Query
        {
            UserId = members[0].Id,
            Subject = "Receipt for my donation",
            Message = "Good afternoon. I donated to the School Kits campaign last month but did not receive a receipt. Could you confirm the transaction reference?",
            Status = QueryStatuses.Resolved,
            CreatedAt = now.AddDays(-20),
            UpdatedAt = now.AddDays(-19)
        };
        queryOne.Replies.Add(new QueryReply
        {
            AdminUserId = admin.Id,
            Message = "Thank you for your generosity. Your receipt has been generated and the transaction reference appears on your donation history page. Please reply here if anything is missing.",
            CreatedAt = now.AddDays(-19)
        });

        _db.Queries.AddRange(queryOne, new Query
        {
            UserId = members[2].Id,
            Subject = "Volunteering at the tailoring cooperative",
            Message = "I am a tailor by profession and would like to volunteer as an instructor for the weekend sessions in Islamabad. What is the process?",
            Status = QueryStatuses.Open,
            CreatedAt = now.AddDays(-4)
        });

        _db.Invitations.AddRange(
            new Invitation
            {
                Title = "Annual Donors & Volunteers Gathering",
                Description = "Join our team, partner organisations and programme participants for an evening of stories from the field, a programme update and the launch of next year's plan. Refreshments will be served.",
                EventDate = now.AddDays(24), Location = "Arts Council of Pakistan, Karachi",
                Status = InvitationStatuses.Pending, CreatedAt = now.AddDays(-5)
            },
            new Invitation
            {
                Title = "Digital Skills Hub — Cohort 3 Opening",
                Description = "Members in Karachi are warmly invited to the opening of the third digital skills cohort. Meet the trainers and the new students.",
                EventDate = now.AddDays(12), Location = "Digital Hub, Shahrah-e-Faisal, Karachi",
                UserId = members[1].Id, Status = InvitationStatuses.Pending, CreatedAt = now.AddDays(-3)
            });

        _db.ContactMessages.AddRange(
            new ContactMessage
            {
                FullName = "Chidi Nwosu", Email = "chidi.nwosu@example.com",
                Subject = "Corporate partnership enquiry",
                Message = "Hello, our company would like to support the school kits campaign through a staff payroll giving scheme. Who should we speak to?",
                CreatedAt = now.AddDays(-2)
            },
            new ContactMessage
            {
                FullName = "Sarah Kimani", Email = "sarah.kimani@example.com",
                Subject = "Media request",
                Message = "I am a journalist writing about community-led education programmes and would like to interview your programme lead.",
                CreatedAt = now.AddDays(-1), IsRead = true
            });

        await _db.SaveChangesAsync();

        _logger.LogInformation("Give-AID database seeded successfully. Demo member password is controlled by Seed:DemoMemberPassword.");

        if (admin.PasswordHash.Length > 0)
        {
            _logger.LogInformation("Administrator account: {Email}", admin.Email);
        }
    }

    private async Task EnsureRolesAsync()
    {
        if (!await _db.Roles.AnyAsync(r => r.Name == Roles.Admin))
        {
            _db.Roles.Add(new Role { Name = Roles.Admin, Description = "Full access to the administration panel." });
        }

        if (!await _db.Roles.AnyAsync(r => r.Name == Roles.Member))
        {
            _db.Roles.Add(new Role { Name = Roles.Member, Description = "Registered donor and programme participant." });
        }

        await _db.SaveChangesAsync();
    }

    private async Task<User> EnsureAdministratorAsync()
    {
        var adminRole = await _db.Roles.SingleAsync(r => r.Name == Roles.Admin);
        var email = (_configuration["Seed:AdminEmail"] ?? "giveaid.official0@gmail.com").Trim().ToLowerInvariant();
        var password = _configuration["Seed:AdminPassword"];

        var generated = false;
        if (string.IsNullOrWhiteSpace(password))
        {
            password = GenerateStrongPassword();
            generated = true;
        }

        var admin = new User
        {
            FullName = "Give-AID Administrator",
            Email = email,
            RoleId = adminRole.Id,
            IsActive = true,
            TermsAccepted = true,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = _passwordHasher.HashPassword(admin, password);

        _db.Users.Add(admin);
        await _db.SaveChangesAsync();

        if (generated)
        {
            try
            {
                var folder = Path.Combine(_environment.ContentRootPath, "App_Data");
                Directory.CreateDirectory(folder);
                await File.WriteAllTextAsync(
                    Path.Combine(folder, "admin-credentials.txt"),
                    $"Give-AID administrator account (generated {DateTime.Now:u}){Environment.NewLine}" +
                    $"Email: {admin.Email}{Environment.NewLine}Password: {password}{Environment.NewLine}" +
                    "Change this password after the first login and delete this file.");

                _logger.LogWarning("Generated administrator password written to App_Data/admin-credentials.txt. Change it after first login.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Administrator account created but the credentials file could not be written.");
            }
        }

        return admin;
    }

    private User NewMember(string fullName, string email, string phone, string address, int roleId, string password, DateTime createdAt)
    {
        var user = new User
        {
            FullName = fullName,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            RoleId = roleId,
            IsActive = true,
            TermsAccepted = true,
            CreatedAt = createdAt
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, password);
        return user;
    }

    private static string GenerateStrongPassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnopqrstuvwxyz";
        const string digits = "23456789";
        const string symbols = "!@#$%*?";
        var all = upper + lower + digits + symbols;
        var chars = new List<char>
        {
            upper[Random.Shared.Next(upper.Length)],
            lower[Random.Shared.Next(lower.Length)],
            digits[Random.Shared.Next(digits.Length)],
            symbols[Random.Shared.Next(symbols.Length)]
        };
        while (chars.Count < 16)
        {
            chars.Add(all[Random.Shared.Next(all.Length)]);
        }
        return new string(chars.OrderBy(_ => Random.Shared.Next()).ToArray());
    }
}
