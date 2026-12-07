USE [RestaurantManagementDB]
GO
/****** Object:  Table [dbo].[EmployeeData]    Script Date: 5/12/2024 8:43:28 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EmployeeData](
	[Emp_ID] [nvarchar](15) NOT NULL,
	[Emp_Name] [nvarchar](20) NOT NULL,
	[Emp_Salary] [int] NOT NULL,
	[Emp_DateOfBirth] [date] NOT NULL,
	[Emp_PhoneNumber] [nvarchar](11) NOT NULL,
	[Emp_JoiningDate] [date] NOT NULL,
	[Emp_Leave] [int] NULL,
 CONSTRAINT [PK_EmployeeData] PRIMARY KEY CLUSTERED 
(
	[Emp_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
/****** Object:  Table [dbo].[UserInfo]    Script Date: 5/12/2024 8:43:28 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
SET ANSI_PADDING ON
GO
CREATE TABLE [dbo].[UserInfo](
	[UserID] [varchar](20) NOT NULL,
	[Username] [varchar](20) NOT NULL,
	[Password] [varchar](15) NOT NULL,
	[Role] [varchar](12) NOT NULL,
 CONSTRAINT [PK_UserInfo] PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
SET ANSI_PADDING OFF
GO
INSERT [dbo].[EmployeeData] ([Emp_ID], [Emp_Name], [Emp_Salary], [Emp_DateOfBirth], [Emp_PhoneNumber], [Emp_JoiningDate], [Emp_Leave]) VALUES (N'R-30', N'Navid', 15000, CAST(N'2002-03-24' AS Date), N'01623322311', CAST(N'2024-01-13' AS Date), NULL)
INSERT [dbo].[EmployeeData] ([Emp_ID], [Emp_Name], [Emp_Salary], [Emp_DateOfBirth], [Emp_PhoneNumber], [Emp_JoiningDate], [Emp_Leave]) VALUES (N'R-31', N'Soumik', 10000, CAST(N'2001-05-31' AS Date), N'01316789123', CAST(N'2024-02-15' AS Date), NULL)
INSERT [dbo].[EmployeeData] ([Emp_ID], [Emp_Name], [Emp_Salary], [Emp_DateOfBirth], [Emp_PhoneNumber], [Emp_JoiningDate], [Emp_Leave]) VALUES (N'R-32', N'Siam', 9000, CAST(N'2000-09-27' AS Date), N'01832458765', CAST(N'2023-05-12' AS Date), NULL)
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'1', N'1', N'1', N'Manager')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'122sdd', N'dddv', N'cfddd', N'dd')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'a', N'as', N'sd', N'sa')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'R-1', N'Riajul', N'1', N'Owner')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'R-20', N'Hadi', N'1234', N'Employee')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'R-22', N'Shihab', N'47101', N'Manager')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'R-30', N'Mamun magi', N'1245', N'Employee')
INSERT [dbo].[UserInfo] ([UserID], [Username], [Password], [Role]) VALUES (N'R-98', N'Atik', N'46684', N'Employee')
