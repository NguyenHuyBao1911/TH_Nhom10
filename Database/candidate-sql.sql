IF DB_ID(N'Candidates') IS NULL CREATE DATABASE [Candidates];
GO
USE [Candidates]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Candidate](
	[CVNo] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[EmailAddress] [nvarchar](100) NOT NULL,
	[WorkExperienceYear] [int] NULL,
	[ExpectedSalary] [decimal](18, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[CVNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CandidateSkill](
	[CVNo] [int] NOT NULL,
	[SkillNo] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CVNo] ASC,
	[SkillNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Job](
	[JobId] [int] IDENTITY(1,1) NOT NULL,
	[JobTitle] [nvarchar](100) NOT NULL,
	[JobDescription] [nvarchar](max) NULL,
	[RequiredSkillId] [int] NOT NULL,
	[RequiredExperience] [int] NOT NULL,
	[RequiredMaxSalary] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[JobId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Skill](
	[SkillNo] [int] IDENTITY(1,1) NOT NULL,
	[SkillName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SkillNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Candidate] ON 

INSERT [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES (0, N'Nguyễn Văn A', N'a@gmail.com', 2, CAST(5000.00 AS Decimal(18, 2)))
INSERT [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES (1, N'Nguyễn Văn B', N'b@gmail.com', 3, CAST(6000.00 AS Decimal(18, 2)))
INSERT [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES (2, N'Nguyễn Văn C', N'c@gmail.com', 5, CAST(6000.00 AS Decimal(18, 2)))
INSERT [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES (3, N'Nguyễn Văn D', N'd@gmail.com', 4, CAST(3000.00 AS Decimal(18, 2)))
INSERT [dbo].[Candidate] ([CVNo], [FullName], [EmailAddress], [WorkExperienceYear], [ExpectedSalary]) VALUES (4, N'Nguyễn Văn E', N'e@gmail.com', NULL, NULL)
SET IDENTITY_INSERT [dbo].[Candidate] OFF
GO
SET IDENTITY_INSERT [dbo].[Skill] ON 

INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (14, N'AI')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (17, N'Android app development (Kotlin)')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (9, N'C#')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (15, N'Data Analysis')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (13, N'HTML, CSS, Javascript')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (16, N'iOS app development (Swift)')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (10, N'Java')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (12, N'Python')
INSERT [dbo].[Skill] ([SkillNo], [SkillName]) VALUES (11, N'Spring Boot (Java)')
SET IDENTITY_INSERT [dbo].[Skill] OFF
GO
SET ANSI_PADDING ON
GO

ALTER TABLE [dbo].[Candidate] ADD UNIQUE NONCLUSTERED 
(
	[EmailAddress] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO

ALTER TABLE [dbo].[Skill] ADD UNIQUE NONCLUSTERED 
(
	[SkillName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Candidate] ADD  DEFAULT (NULL) FOR [WorkExperienceYear]
GO
ALTER TABLE [dbo].[Candidate] ADD  DEFAULT (NULL) FOR [ExpectedSalary]
GO
ALTER TABLE [dbo].[CandidateSkill]  WITH CHECK ADD FOREIGN KEY([SkillNo])
REFERENCES [dbo].[Skill] ([SkillNo])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[CandidateSkill]  WITH CHECK ADD FOREIGN KEY([CVNo])
REFERENCES [dbo].[Candidate] ([CVNo])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Job]  WITH CHECK ADD FOREIGN KEY([RequiredSkillId])
REFERENCES [dbo].[Skill] ([SkillNo])
GO


INSERT dbo.CandidateSkill (CVNo, SkillNo) VALUES
(0,9),(0,11),(1,9),(1,10),(2,12),(2,13),(3,10),(3,11),(4,10),(4,12),(4,13);
INSERT dbo.Job (JobTitle,JobDescription,RequiredSkillId,RequiredExperience,RequiredMaxSalary) VALUES
(N'Senior Full Stack Developer C#',N'Lập trình C#',9,1,7000),
(N'Chuyên viên lập trình Web',N'Phát triển giao diện web',13,2,7000),
(N'Python Developer',N'Phát triển ứng dụng Python',12,3,6500);
GO
