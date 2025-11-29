export interface Appointment {
    id: number;
    doctorId: number;
    patientId: number;
    appointmentDate: string;
    startTime: string;
    endTime: string;   
    status: string;
  }
  