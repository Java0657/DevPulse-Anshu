export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
}

export interface Project {
  id: number;
  title: string;
  description: string;
  longDescription?: string;
  technologies: string;
  gitHubUrl?: string;
  liveUrl?: string;
  imageUrl?: string;
  category: string;
  displayOrder: number;
  isFeatured: boolean;
  isPublished: boolean;
  viewCount: number;
  createdAt: string;
}

export interface Skill {
  id: number;
  name: string;
  category: string;
  proficiencyLevel: number;
  displayOrder: number;
  iconClass?: string;
}

export interface Experience {
  id: number;
  company: string;
  role: string;
  description: string;
  startDate: string;
  endDate?: string;
  isCurrent: boolean;
  displayOrder: number;
}

export interface ContactForm {
  name: string;
  email: string;
  subject: string;
  message: string;
}

export interface ContactMessage extends ContactForm {
  id: number;
  isRead: boolean;
  readAt?: string;
  createdAt: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  username: string;
  role: string;
}

export interface DashboardAnalytics {
  totalProjects: number;
  publishedProjects: number;
  totalSkills: number;
  totalExperiences: number;
  totalContactMessages: number;
  unreadContactMessages: number;
  totalProjectViews: number;
  totalSiteVisits: number;
}

export interface ProjectViewCount {
  projectId: number;
  title: string;
  viewCount: number;
  category: string;
}

export interface SkillDistribution {
  category: string;
  skillCount: number;
  averageProficiency: number;
}

export interface DailyVisitStat {
  visitDate: string;
  visitCount: number;
}

export interface ContactSummary {
  totalMessages: number;
  unreadMessages: number;
  todayMessages: number;
  thisWeekMessages: number;
}

export interface LiveStats {
  liveVisitors: number;
  totalSiteVisits: number;
}

export interface ContactNotification {
  id: number;
  name: string;
  email: string;
  subject: string;
  message: string;
  createdAt: string;
}

export interface CreateProject {
  title: string;
  description: string;
  longDescription?: string;
  technologies: string;
  gitHubUrl?: string;
  liveUrl?: string;
  imageUrl?: string;
  category: string;
  displayOrder: number;
  isFeatured: boolean;
  isPublished: boolean;
}

export interface CreateSkill {
  name: string;
  category: string;
  proficiencyLevel: number;
  displayOrder: number;
  iconClass?: string;
}

export interface CreateExperience {
  company: string;
  role: string;
  description: string;
  startDate: string;
  endDate?: string;
  isCurrent: boolean;
  displayOrder: number;
}
