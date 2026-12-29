SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT ON;

IF OBJECT_ID(N'[ReadingHistory]') IS NULL OR OBJECT_ID(N'[Comments]') IS NOT NULL
    THROW 50000, N'Run this script on the database of this application, after its first start has created the tables.', 1;

DECLARE @Now datetime2 = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Bangladesh Standard Time' AS datetime2);

BEGIN TRANSACTION;

DELETE FROM [ReadingHistory];
DELETE FROM [Bookmarks];
DELETE FROM [Articles];
DELETE FROM [Categories];
DELETE FROM [Users];

SET IDENTITY_INSERT [Users] ON;
INSERT INTO [Users] ([UserId], [Name], [Email], [PasswordHash], [AvatarPath], [RoleId], [CreatedAt]) VALUES (1, N'Editorial Desk', N'admin@meridiannewsfolio.local', 'PBKDF2$100000$jd/IXBI/Ym7DaG2NDFuWNg==$kxaWlLu/j60dEo8ANE6UJnRNWwGw0ovTBw3yXa9ylNk=', N'/images/avatars/editorial-desk.png', 1, '2026-09-29T09:00:00');
INSERT INTO [Users] ([UserId], [Name], [Email], [PasswordHash], [AvatarPath], [RoleId], [CreatedAt]) VALUES (2, N'Farhana Rahman', N'farhana@meridiannewsfolio.local', 'PBKDF2$100000$KQLPEWUJfDWHX6+7tIfI/A==$zh6QoHVq06rxfaP484sTdCCIUQxekdWl+T/dGUsrjO0=', N'/images/avatars/farhana-rahman.png', 3, '2026-09-30T09:00:00');
INSERT INTO [Users] ([UserId], [Name], [Email], [PasswordHash], [AvatarPath], [RoleId], [CreatedAt]) VALUES (3, N'Tanvir Ahmed', N'tanvir@meridiannewsfolio.local', 'PBKDF2$100000$Xbb0lu+7wDB18p8QFXxVDQ==$RruvZut5uMDiS9DBpSXnJUuFq+ghQpZx5pZNbuZpeRA=', N'/images/avatars/tanvir-ahmed.png', 3, '2026-10-01T09:00:00');
INSERT INTO [Users] ([UserId], [Name], [Email], [PasswordHash], [AvatarPath], [RoleId], [CreatedAt]) VALUES (4, N'Nusrat Jahan', N'nusrat@meridiannewsfolio.local', 'PBKDF2$100000$G4NnNIuer3HX5XFl0ViMaA==$xC+Py+Y1t8x9nKlbSMvB6kO9FK5CjWek3vuxH7j0CrI=', N'/images/avatars/nusrat-jahan.png', 2, '2026-10-02T09:00:00');
INSERT INTO [Users] ([UserId], [Name], [Email], [PasswordHash], [AvatarPath], [RoleId], [CreatedAt]) VALUES (5, N'Imran Hossain', N'imran@meridiannewsfolio.local', 'PBKDF2$100000$Wzxpp4uepYVqBTt2GD1+kQ==$Up2i/QLFHmXl70vLjjuaD/Oy9CxO7WU78ZfLld8Hq14=', N'/images/avatars/imran-hossain.png', 2, '2026-10-03T09:00:00');
INSERT INTO [Users] ([UserId], [Name], [Email], [PasswordHash], [AvatarPath], [RoleId], [CreatedAt]) VALUES (6, N'Sadia Islam', N'sadia@meridiannewsfolio.local', 'PBKDF2$100000$7v7dRpERhK2g/D6ifw8N6g==$YGGnAv5N6lZZJeLbSJIUDpqWAcIdQ1kn1BlSaw4XVrg=', N'/images/avatars/sadia-islam.png', 2, '2026-10-04T09:00:00');
SET IDENTITY_INSERT [Users] OFF;

SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (1, N'Bangladesh', N'বাংলাদেশ');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (2, N'World', N'বিশ্ব');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (3, N'Politics', N'রাজনীতি');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (4, N'Business', N'অর্থনীতি');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (5, N'Technology', N'প্রযুক্তি');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (6, N'Education', N'শিক্ষা');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (7, N'Sports', N'খেলা');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (8, N'Entertainment', N'বিনোদন');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (9, N'Health', N'স্বাস্থ্য');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (10, N'Environment', N'পরিবেশ');
INSERT INTO [Categories] ([CategoryId], [Name], [NameBn]) VALUES (11, N'Science', N'বিজ্ঞান');
SET IDENTITY_INSERT [Categories] OFF;

SET IDENTITY_INSERT [Articles] ON;
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (1, N'Dhaka commuters welcome later evening trains as winter fog slows the roads', N'dhaka-commuters-welcome-later-evening-trains-as-winter-fog-slows-the-roads', N'Rail operators in the capital have extended weekday evening services for December, giving office workers and students a warmer, quicker way home on foggy nights.', N'Commuters in Dhaka are getting more time to travel home this December after rail operators extended evening services on weekdays.

Passengers at several stations said the later trains help them avoid slow, foggy roads, especially on days when year-end meetings or classes run late.

> "I used to watch the clock all evening. Now I can finish my work and still be home for dinner," said one office worker.

## What happens next

Operators will study passenger numbers through January before deciding whether to keep the new timetable permanently.

Transport planners say reliable evening services are one of the simplest ways to persuade people to leave their cars at home.', '2026-12-27T05:24:00', N'images/articles/01-en-bangladesh.jpg', 1, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (2, N'Online booking eases the year-end rush for container checks in Chattogram', N'online-booking-eases-the-year-end-rush-for-container-checks-in-chattogram', N'Traders say booking inspection slots online has cut the time containers wait in the yard, just as December shipments reach their peak.', N'Traders using the port in Chattogram say an online booking system for container inspections is helping them through the busy year-end season.

Instead of queuing for a slot, agents now choose a time online and receive a confirmation message on their phones.

## Why December matters

Garment exporters said quick checks count most in the last weeks of the year, when even a short delay can mean a missed vessel and an unhappy buyer.

Port users now want more document checks to move online in the new year so that paper forms can be phased out completely.', '2026-12-26T06:36:00', N'images/articles/02-en-bangladesh.jpg', 1, 3, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (3, N'Northern farmers choose drought-tolerant rice as winter planting begins', N'northern-farmers-choose-drought-tolerant-rice-as-winter-planting-begins', N'Growers in northern districts are preparing seedbeds for rice varieties that need less water, after several seasons of late and uneven rainfall.', N'As the winter planting season begins, farmers in northern Bangladesh are switching to rice varieties that can survive longer dry spells, agricultural extension workers say.

The new varieties mature faster and need fewer rounds of irrigation, which also lowers fuel costs for diesel pumps.

Some farmers remain cautious. They are planting the new seed on part of their land and keeping traditional varieties on the rest.

## Learning from the neighbours

Extension officers are setting up demonstration plots so that farmers can compare yields for themselves at harvest time.

They are also advising growers to cover seedbeds at night, because cold and fog can damage young plants.', '2026-12-24T04:12:00', N'images/articles/03-en-bangladesh.jpg', 1, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (4, N'Rural payment startups close the year with fresh investment', N'rural-payment-startups-close-the-year-with-fresh-investment', N'Investors are backing startups that bring mobile wallets and small loans to village shops, according to founders who closed funding rounds this quarter.', N'Fintech startups that serve rural shopkeepers are ending the year with fresh investment, founders say.

Their apps let small shops accept digital payments, track daily sales and apply for short-term stock loans from a phone.

## Tougher questions from investors

Founders said investors now ask detailed questions about profits and repayment rates, and favour companies with steady revenue over fast growth.

Industry groups hope the new year will bring simpler rules for digital lending, so that more small businesses can borrow safely.', '2026-12-25T18:36:00', N'images/articles/04-en-business.jpg', 4, 3, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (5, N'Three uncapped players named in squad for January tri-series', N'three-uncapped-players-named-in-squad-for-january-tri-series', N'Selectors have named a fifteen-player squad for next month''s tri-series, with three uncapped players rewarded for strong domestic seasons.', N'Three uncapped players have been named in the fifteen-player national squad for the tri-series in January.

The selection panel said the squad balances experience with youth and gives the captain options for different pitch conditions.

Two fast bowlers return after recovering from injury, while the top order is expected to stay largely unchanged.

## Camp under lights

The squad will gather in the first week of the new year for a training camp. Practice matches under lights will help the players get used to evening dew, which often makes the ball harder to grip in winter.', '2026-12-26T23:24:00', N'images/articles/05-en-sports.jpg', 7, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (6, N'Universities open January admissions for evening degree programmes', N'universities-open-january-admissions-for-evening-degree-programmes', N'Several universities are adding evening and weekend programmes from January after a sharp rise in applications from students who also hold full-time jobs.', N'Universities are opening admissions for more evening and weekend degree programmes, with new classes due to start in January.

The programmes combine classroom sessions with recorded lectures, so students can catch up after shifts or family duties.

Administrators said demand is strongest in business, computing and public health.

## What students are asking for

Student groups want libraries and support services to stay open later, so that evening students get the same help as everyone else.', '2026-12-22T21:00:00', N'images/articles/06-en-education.jpg', 6, 3, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (7, N'Coastal nations end the year with a joint storm-warning plan', N'coastal-nations-end-the-year-with-a-joint-storm-warning-plan', N'A group of coastal nations has agreed to share storm data, use common warning levels in ports and jointly fund early-warning stations along busy shipping routes.', N'Delegates from a regional group of coastal nations have closed their final meeting of 2026 with a joint plan to warn ships and coastal communities earlier about extreme storms.

Weather agencies will share real-time data, and ports will use a common set of warning levels, so operators receive the same message wherever they dock.

## Shared costs

A shared fund will pay for buoys, coastal radar and training. Smaller members said the arrangement gives them tools they could not afford alone.

The plan still needs approval from national governments. The first stations are expected before the 2027 storm season.', '2026-12-26T16:12:00', N'images/articles/07-en-world.jpg', 2, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (8, N'New cross-border rail freight link halves journey times', N'new-cross-border-rail-freight-link-halves-journey-times', N'Early figures from a new freight rail connection between neighbouring countries show goods moving in about half the time taken by road.', N'The first weeks of service on a new cross-border freight rail link show journey times roughly halved compared with trucks.

Customs officers inspect sealed containers at inland terminals instead of at the border, removing long queues.

Winter fog, which often slows trucks on the highways, has made the difference even clearer this month.

Exporters of fresh vegetables said faster journeys mean less spoilage and better prices. Operators plan more weekly trains in the new year, once additional wagons arrive.', '2026-12-21T13:48:00', N'images/articles/08-en-world.jpg', 2, 3, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (9, N'A year of AI coding assistants: faster drafts, but humans still review', N'a-year-of-ai-coding-assistants-faster-drafts-but-humans-still-review', N'Developers looking back on 2026 say AI assistants now draft tests and explain old code, but every change still goes through human review before it ships.', N'Software teams looking back on 2026 say AI coding assistants have moved from experiments to everyday tools.

Teams use them to draft unit tests, summarise pull requests and explain unfamiliar parts of older codebases.

## Trust, but check

Engineering leads said suggestions can be confidently wrong or ignore security rules, so code review remains mandatory.

> "It writes the first draft. We still own the final one," said one team lead.

Several companies plan workshops in January on checking generated code and keeping sensitive data out of external tools.', '2026-12-26T11:24:00', N'images/articles/09-en-technology.jpg', 5, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (11, N'Clinics open in the evenings for winter vaccination drive', N'clinics-open-in-the-evenings-for-winter-vaccination-drive', N'Public clinics will open in the evenings and at weekends during the winter vaccination drive to reach people who cannot attend during working hours.', N'Public clinics will stay open in the evenings and at weekends during this winter''s vaccination campaign.

Older people, pregnant women and people with long-term illnesses are being prioritised, and mobile teams will visit remote areas.

Health workers will also offer blood pressure checks during visits, reaching people who rarely see a doctor.

## Before you go

Clinic staff ask visitors to bring any earlier vaccination card and to wear clothing that makes it easy to reach the upper arm.', '2026-12-24T23:24:00', N'images/articles/11-en-health.jpg', 9, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (13, N'Rooftop solar cuts school electricity bills by a third in its first year', N'rooftop-solar-cuts-school-electricity-bills-by-a-third-in-its-first-year', N'Schools that installed rooftop solar panels last year have reduced their electricity bills by about a third, and the scheme will expand in 2027.', N'Public schools with rooftop solar panels are ending their first full year with electricity bills cut by around a third.

The panels produce most of their power during school hours, when demand is highest.

## A lesson on the roof

Teachers use the systems in science classes, with displays showing how much energy the panels produce each day. Pupils have been comparing the shorter days of December with the long days of June.

The scheme will expand to more districts in 2027, starting with schools that suffer frequent power cuts.', '2026-12-26T01:48:00', N'images/articles/13-en-environment.jpg', 10, 2, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (14, N'Student-built satellite sends home its first images from orbit', N'student-built-satellite-sends-home-its-first-images-from-orbit', N'A small satellite designed and built by university students has sent its first images back to Earth, a bright end to three years of work.', N'A small satellite built by university students has sent its first images from orbit, weeks after launch on a shared rocket mission.

The satellite carries a camera for monitoring crops and water bodies, and students track it from a campus ground station.

> "The whole room went quiet, and then everyone cheered," said one student who was on shift when the first image arrived.

The team spent three years designing and testing the satellite, including vibration and temperature tests.

The images will be shared with other researchers, and a second satellite with a sharper camera is planned.', '2026-12-26T09:00:00', N'images/articles/14-en-science.jpg', 11, 3, 3, 'en');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (15, N'কুয়াশার সন্ধ্যায় বাড়তি ট্রেনে স্বস্তি ঢাকার যাত্রীদের', N'কুয়াশার-সন্ধ্যায়-বাড়তি-ট্রেনে-স্বস্তি-ঢাকার-যাত্রীদের', N'ডিসেম্বরে কর্মদিবসের সন্ধ্যায় রেলসেবার সময় বাড়ানো হয়েছে। এতে কুয়াশা ও যানজট এড়িয়ে সহজে বাড়ি ফিরছেন কর্মজীবী ও শিক্ষার্থীরা।', N'কর্মদিবসে সন্ধ্যার রেলসেবার সময় বাড়ানোয় এই ডিসেম্বরে ঢাকার যাত্রীরা বাড়ি ফেরার জন্য আরও বেশি সময় পাচ্ছেন।

বিভিন্ন স্টেশনে যাত্রীরা জানান, শেষ ট্রেন দেরিতে ছাড়ায় কুয়াশাঢাকা সড়কের যানজট এড়ানো সহজ হয়েছে। বছরের শেষে অফিস বা ক্লাস দেরিতে শেষ হলেও এখন আর দুশ্চিন্তা থাকে না।

> "আগে সারা সন্ধ্যা ঘড়ি দেখতাম। এখন কাজ শেষ করে নিশ্চিন্তে বাড়ি ফিরি," বললেন এক চাকরিজীবী।

## এরপর কী

জানুয়ারি পর্যন্ত যাত্রীসংখ্যা পর্যবেক্ষণ করে নতুন সময়সূচি স্থায়ী করা হবে কি না, সে সিদ্ধান্ত নেবেন পরিচালনাকারীরা।

পরিবহন পরিকল্পনাবিদদের মতে, নির্ভরযোগ্য সন্ধ্যার সেবা মানুষকে ব্যক্তিগত গাড়ি ছেড়ে গণপরিবহনে উৎসাহিত করে।', '2026-12-27T04:12:00', N'images/articles/15-bn-bangladesh.jpg', 1, 2, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (16, N'বছরের শেষের ব্যস্ততায় চট্টগ্রামে কনটেইনার পরীক্ষায় গতি এনেছে অনলাইন বুকিং', N'বছরের-শেষের-ব্যস্ততায়-চট্টগ্রামে-কনটেইনার-পরীক্ষায়-গতি-এনেছে-অনলাইন-বুকিং', N'কনটেইনার পরীক্ষার সময় এখন অনলাইনে বুক করা যাচ্ছে। ব্যবসায়ীরা বলছেন, ডিসেম্বরের ব্যস্ততার মধ্যেও ইয়ার্ডে পণ্যের অপেক্ষা কমেছে।', N'চট্টগ্রামের বন্দরে কনটেইনার পরীক্ষার অনলাইন বুকিং চালু হওয়ায় বছরের শেষের ব্যস্ত সময়েও পণ্য দ্রুত খালাস হচ্ছে বলে জানিয়েছেন ব্যবহারকারীরা।

আগে পরীক্ষার জন্য লাইনে দাঁড়াতে হতো। এখন এজেন্টরা অনলাইনে সময় বেছে নিয়ে মোবাইলেই নিশ্চিতকরণ বার্তা পাচ্ছেন।

## কেন ডিসেম্বর গুরুত্বপূর্ণ

তৈরি পোশাক রপ্তানিকারকেরা বলছেন, বছরের শেষ কয়েক সপ্তাহে সামান্য দেরিতেও জাহাজ ধরতে না পারার ঝুঁকি থাকে। তাই এ সময় দ্রুত পরীক্ষা সবচেয়ে বেশি কাজে আসে।

নতুন বছরে অন্যান্য কাগজপত্র যাচাইও এই ব্যবস্থায় আনার দাবি জানিয়েছেন তাঁরা।', '2026-12-26T13:48:00', N'images/articles/16-bn-bangladesh.jpg', 1, 3, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (17, N'শীতের আবাদে খরাসহিষ্ণু ধানে ঝুঁকছেন উত্তরাঞ্চলের কৃষকেরা', N'শীতের-আবাদে-খরাসহিষ্ণু-ধানে-ঝুঁকছেন-উত্তরাঞ্চলের-কৃষকেরা', N'কয়েক মৌসুমের অনিয়মিত বৃষ্টির পর উত্তরাঞ্চলের কৃষকেরা এবার কম পানিতে ফলন দেয় এমন ধানের বীজতলা তৈরি করছেন।', N'শীতের আবাদ শুরু হতেই উত্তরাঞ্চলের কৃষকেরা খরাসহিষ্ণু ধানের জাত বেছে নিচ্ছেন বলে জানিয়েছেন কৃষি সম্প্রসারণকর্মীরা।

নতুন জাতের ধান দ্রুত পাকে এবং সেচ কম লাগে, ফলে ডিজেলচালিত পাম্পের খরচও কমে।

কিছু কৃষক অবশ্য সতর্ক। তাঁরা জমির একটি অংশে নতুন জাত আর বাকি অংশে পুরোনো জাত চাষ করছেন।

## বীজতলার যত্ন

ফলন তুলনা করে দেখার জন্য মাঠ প্রদর্শনীর আয়োজন করছেন সম্প্রসারণ কর্মকর্তারা। ঘন কুয়াশা ও ঠান্ডা থেকে চারা বাঁচাতে রাতে বীজতলা ঢেকে রাখার পরামর্শও দিচ্ছেন তাঁরা।', '2026-12-24T16:12:00', N'images/articles/17-bn-bangladesh.jpg', 1, 2, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (18, N'শীতের সকালে ম্যানগ্রোভের চারা রোপণে শত শত স্বেচ্ছাসেবক', N'শীতের-সকালে-ম্যানগ্রোভের-চারা-রোপণে-শত-শত-স্বেচ্ছাসেবক', N'ভাঙনপ্রবণ একটি উপকূলীয় এলাকায় শত শত স্বেচ্ছাসেবক ম্যানগ্রোভের চারা রোপণ করেছেন। দীর্ঘ মেয়াদে ঝড়ের ক্ষতি কমানোই লক্ষ্য।', N'সপ্তাহান্তে শীতের সকালে শত শত স্বেচ্ছাসেবক একটি ভাঙনপ্রবণ উপকূলে ম্যানগ্রোভের চারা রোপণ করেছেন।

ম্যানগ্রোভের শিকড় পলি ধরে রাখে এবং ঢেউয়ের শক্তি কমায়, ফলে ঝড়ের সময় গ্রামগুলো কিছুটা সুরক্ষা পায়।

> "আজ যে চারা লাগালাম, একদিন সেটাই আমাদের গ্রামকে আগলে রাখবে," বললেন এক তরুণ স্বেচ্ছাসেবক।

স্থানীয় সংগঠনগুলো দুই বছর চারাগুলোর যত্ন নেবে এবং মারা যাওয়া চারার জায়গায় নতুন চারা লাগাবে।', '2026-12-21T06:36:00', N'images/articles/18-bn-bangladesh.jpg', 1, 3, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (19, N'বছরের শেষে নতুন বিনিয়োগ পেল গ্রামের দোকানের ডিজিটাল সেবা', N'বছরের-শেষে-নতুন-বিনিয়োগ-পেল-গ্রামের-দোকানের-ডিজিটাল-সেবা', N'গ্রামের ছোট দোকানে মোবাইল ওয়ালেট ও স্বল্পমেয়াদি ঋণসেবা পৌঁছে দেওয়া স্টার্টআপগুলো বছরের শেষ প্রান্তিকে নতুন বিনিয়োগ পেয়েছে।', N'গ্রামের দোকানদারদের ডিজিটাল সেবা দেওয়া ফিনটেক স্টার্টআপগুলো নতুন বিনিয়োগ নিয়ে বছর শেষ করছে বলে জানিয়েছেন উদ্যোক্তারা।

তাঁদের অ্যাপের মাধ্যমে দোকানিরা ডিজিটাল পেমেন্ট নিতে, বিক্রির হিসাব রাখতে এবং মালামাল কেনার জন্য স্বল্পমেয়াদি ঋণের আবেদন করতে পারেন।

## বিনিয়োগকারীদের কঠিন প্রশ্ন

উদ্যোক্তারা বলছেন, বিনিয়োগকারীরা এখন মুনাফা ও ঋণ পরিশোধের হার নিয়ে খুঁটিনাটি জানতে চান।

নতুন বছরে ডিজিটাল ঋণের নিয়ম আরও সহজ হবে বলে আশা করছে শিল্প সংগঠনগুলো।', '2026-12-25T11:24:00', N'images/articles/19-bn-business.jpg', 4, 2, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (20, N'জানুয়ারির ত্রিদেশীয় সিরিজের দলে তিন নতুন মুখ', N'জানুয়ারির-ত্রিদেশীয়-সিরিজের-দলে-তিন-নতুন-মুখ', N'আগামী মাসের ত্রিদেশীয় সিরিজের জন্য ১৫ সদস্যের দল ঘোষণা করেছেন নির্বাচকেরা। ঘরোয়া ক্রিকেটে ভালো খেলে জায়গা পেয়েছেন তিন নতুন খেলোয়াড়।', N'জানুয়ারির ত্রিদেশীয় সিরিজের জন্য ১৫ সদস্যের জাতীয় দল ঘোষণা করা হয়েছে। প্রথমবারের মতো ডাক পেয়েছেন তিন ক্রিকেটার।

নির্বাচকেরা জানিয়েছেন, অভিজ্ঞতা আর তারুণ্যের মিশেলে দলটি গড়া হয়েছে, যাতে বিভিন্ন উইকেটে অধিনায়কের হাতে বিকল্প থাকে।

চোট কাটিয়ে দলে ফিরেছেন দুই পেসার। ব্যাটিং অর্ডারে বড় কোনো পরিবর্তনের সম্ভাবনা নেই।

## ফ্লাডলাইটের নিচে প্রস্তুতি

নতুন বছরের প্রথম সপ্তাহে শুরু হবে অনুশীলন ক্যাম্প। শীতের রাতে শিশিরে বল গ্রিপ করা কঠিন হয়, তাই ফ্লাডলাইটের নিচে অনুশীলন ম্যাচ খেলবে দল।', '2026-12-26T21:00:00', N'images/articles/20-bn-sports.jpg', 7, 3, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (21, N'জানুয়ারি থেকে কর্মজীবীদের জন্য আরও সান্ধ্য কোর্স বিশ্ববিদ্যালয়ে', N'জানুয়ারি-থেকে-কর্মজীবীদের-জন্য-আরও-সান্ধ্য-কোর্স-বিশ্ববিদ্যালয়ে', N'চাকরির পাশাপাশি পড়তে চান এমন শিক্ষার্থীদের আবেদন বাড়ায় জানুয়ারি থেকে সান্ধ্য ও ছুটির দিনের নতুন কোর্স চালু করছে কয়েকটি বিশ্ববিদ্যালয়।', N'চাকরিজীবী শিক্ষার্থীদের আবেদন বাড়ায় কয়েকটি বিশ্ববিদ্যালয় সান্ধ্য ও ছুটির দিনের ডিগ্রি কোর্স বাড়াচ্ছে। নতুন ক্লাস শুরু হবে জানুয়ারিতে।

এসব কোর্সে সরাসরি ক্লাসের পাশাপাশি রেকর্ড করা লেকচার থাকে, ফলে কাজ শেষে শিক্ষার্থীরা পড়া পুষিয়ে নিতে পারেন।

## শিক্ষার্থীরা যা চান

সন্ধ্যার শিক্ষার্থীদের জন্য গ্রন্থাগার ও সহায়তা সেবা আরও দেরি পর্যন্ত খোলা রাখার অনুরোধ জানিয়েছে শিক্ষার্থী সংগঠনগুলো।', '2026-12-23T18:36:00', N'images/articles/21-bn-education.jpg', 6, 2, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (22, N'শীতের সন্ধ্যায় রেকর্ড ছবি নিয়ে শুরু স্বাধীন চলচ্চিত্র উৎসব', N'শীতের-সন্ধ্যায়-রেকর্ড-ছবি-নিয়ে-শুরু-স্বাধীন-চলচ্চিত্র-উৎসব', N'এ বছরের স্বাধীন চলচ্চিত্র উৎসবে রেকর্ডসংখ্যক ছবি জমা পড়েছে। নতুন নির্মাতা ও প্রামাণ্যচিত্রের অংশগ্রহণ এবার সবচেয়ে বেশি।', N'রেকর্ডসংখ্যক ছবি জমা পড়ার মধ্য দিয়ে এ সপ্তাহে শুরু হয়েছে বার্ষিক স্বাধীন চলচ্চিত্র উৎসব।

প্রামাণ্যচিত্র বিভাগে সবচেয়ে বেশি ছবি এসেছে। নির্বাচিত ছবির এক-তৃতীয়াংশের বেশি নির্মাণ করেছেন প্রথমবারের নির্মাতারা।

## খোলা আকাশের নিচে সিনেমা

উৎসবে এবার যোগ হয়েছে উন্মুক্ত প্রদর্শনী। গায়ে চাদর জড়িয়ে খোলা আকাশের নিচে বিনা মূল্যে ছবি দেখছেন দর্শকেরা।

সমাপনী রাতে মোবাইল ফোনে নির্মিত সেরা স্বল্পদৈর্ঘ্য চলচ্চিত্রের জন্য নতুন একটি পুরস্কার দেওয়া হবে।', '2026-12-25T23:24:00', N'images/articles/22-bn-entertainment.jpg', 8, 3, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (23, N'ঝড়ের আগাম সতর্কতায় বছরের শেষে এক হলো উপকূলীয় দেশগুলো', N'ঝড়ের-আগাম-সতর্কতায়-বছরের-শেষে-এক-হলো-উপকূলীয়-দেশগুলো', N'ঝড়ের তথ্য ভাগাভাগি, বন্দরে অভিন্ন সতর্কসংকেত এবং আগাম সতর্কতা কেন্দ্র স্থাপনে একমত হয়েছে কয়েকটি উপকূলীয় দেশ।', N'২০২৬ সালের শেষ বৈঠকে তীব্র ঝড় সম্পর্কে জাহাজ ও উপকূলবাসীকে আগেভাগে সতর্ক করার যৌথ পরিকল্পনায় একমত হয়েছে একদল উপকূলীয় দেশ।

আবহাওয়া সংস্থাগুলো তাৎক্ষণিক তথ্য ভাগাভাগি করবে এবং বন্দরগুলো একই সতর্কসংকেত ব্যবহার করবে।

## খরচ ভাগাভাগি

একটি যৌথ তহবিল থেকে বয়া, উপকূলীয় রাডার ও প্রশিক্ষণের খরচ মেটানো হবে। ২০২৭ সালের ঝড়ের মৌসুমের আগেই প্রথম কেন্দ্রগুলো চালুর আশা করা হচ্ছে।', '2026-12-25T06:36:00', N'images/articles/23-bn-world.jpg', 2, 2, 3, 'bn');
INSERT INTO [Articles] ([ArticleId], [Title], [Slug], [Summary], [Content], [PublishDate], [ImagePath], [CategoryId], [AuthorId], [StatusId], [LanguageCode]) VALUES (24, N'কয়েক মিনিটেই পানি পরীক্ষা, গ্রামের জন্য সাশ্রয়ী কিট', N'কয়েক-মিনিটেই-পানি-পরীক্ষা-গ্রামের-জন্য-সাশ্রয়ী-কিট', N'একদল গবেষক এমন একটি কিট তৈরি করেছেন, যা দিয়ে পরিবারগুলো কয়েক মিনিটে খাবার পানির সাধারণ দূষণ পরীক্ষা করতে পারবে।', N'বিশ্ববিদ্যালয়ের একদল গবেষক কম খরচের একটি কিট তৈরি করেছেন, যা দিয়ে কয়েক মিনিটে খাবার পানি পরীক্ষা করা যায়।

কিটে রং বদলানো স্ট্রিপ ও একটি ছাপানো চার্ট আছে, তাই বিদ্যুৎ বা বিশেষ প্রশিক্ষণ লাগে না।

কয়েকটি গ্রামে মাঠপর্যায়ের পরীক্ষায় বেশির ভাগ ক্ষেত্রে ফলাফল ল্যাবরেটরির পরীক্ষার সঙ্গে মিলেছে।

## মনে রাখা জরুরি

গবেষকেরা বলছেন, এটি প্রাথমিক পরীক্ষা। দূষণ ধরা পড়লে ল্যাবরেটরিতে নিশ্চিত হওয়া উচিত। নতুন বছরে আরও কয়েকটি গ্রামে কিটটি পরীক্ষা করা হবে।', '2026-12-23T09:00:00', N'images/articles/24-bn-science.jpg', 11, 3, 3, 'bn');
SET IDENTITY_INSERT [Articles] OFF;

INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (4, 6, DATEADD(MINUTE, -47, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (4, 11, DATEADD(MINUTE, -94, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (4, 21, DATEADD(MINUTE, -141, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (4, 23, DATEADD(MINUTE, -188, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (5, 5, DATEADD(MINUTE, -235, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (5, 20, DATEADD(MINUTE, -282, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (5, 9, DATEADD(MINUTE, -329, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (5, 19, DATEADD(MINUTE, -376, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (6, 13, DATEADD(MINUTE, -423, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (6, 14, DATEADD(MINUTE, -470, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (6, 24, DATEADD(MINUTE, -517, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (6, 22, DATEADD(MINUTE, -564, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (2, 4, DATEADD(MINUTE, -611, @Now));
INSERT INTO [Bookmarks] ([UserId], [ArticleId], [CreatedAt]) VALUES (3, 7, DATEADD(MINUTE, -658, @Now));

INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 6, DATEADD(MINUTE, -92, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 11, DATEADD(MINUTE, -187, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 21, DATEADD(MINUTE, -282, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 23, DATEADD(MINUTE, -377, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 13, DATEADD(MINUTE, -472, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 24, DATEADD(MINUTE, -567, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 1, DATEADD(MINUTE, -662, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (4, 15, DATEADD(MINUTE, -757, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 5, DATEADD(MINUTE, -105, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 20, DATEADD(MINUTE, -200, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 9, DATEADD(MINUTE, -295, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 19, DATEADD(MINUTE, -390, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 4, DATEADD(MINUTE, -485, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 22, DATEADD(MINUTE, -580, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (5, 2, DATEADD(MINUTE, -675, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 13, DATEADD(MINUTE, -118, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 14, DATEADD(MINUTE, -213, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 24, DATEADD(MINUTE, -308, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 22, DATEADD(MINUTE, -403, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 18, DATEADD(MINUTE, -498, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 7, DATEADD(MINUTE, -593, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (6, 3, DATEADD(MINUTE, -688, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (2, 4, DATEADD(MINUTE, -66, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (2, 9, DATEADD(MINUTE, -161, @Now), 4);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (2, 16, DATEADD(MINUTE, -256, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (3, 7, DATEADD(MINUTE, -79, @Now), 3);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (3, 1, DATEADD(MINUTE, -174, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (3, 17, DATEADD(MINUTE, -269, @Now), 1);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (1, 8, DATEADD(MINUTE, -53, @Now), 2);
INSERT INTO [ReadingHistory] ([UserId], [ArticleId], [LastReadAt], [ReadCount]) VALUES (1, 11, DATEADD(MINUTE, -148, @Now), 1);

COMMIT TRANSACTION;
