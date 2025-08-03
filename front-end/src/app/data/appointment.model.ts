export interface Department {
  id: number;
  name: string;
}

export interface Doctor {
  id: number;
  name: string;
}

export interface Appointment {
  id: number;
  name: string;
  email: string;
  phone: string;
  departmentId: number;
  doctorId: number;
  date: Date;
  message: string;
  status?: number;
}
