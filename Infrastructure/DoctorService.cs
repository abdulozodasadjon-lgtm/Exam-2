using Domain;

namespace Infrastructure;


public class DoctorService
{
    List<Doctor> doctors = [];


    public void CreateDoctor(Doctor doc)
    {
        doctors.Add(doc);
    }
    public void GetDoctorById(int id)
    {
        foreach (var doctor in doctors)
        {
            if(doctor.Id == id)
            {
                System.Console.WriteLine($"FullName: {doctor.FullName}\nSpecialization: {doctor.Specialization}");
            }
        }
    }
    public void UpdateDoctor(int id, string fullName, string specialization)
    {
        foreach (var doctor in doctors)
        {
            if(doctor.Id == id)
            {
                doctor.FullName = fullName;
                doctor.Specialization = specialization;
            }
        }
    }
    public void DeleteDoctor(int id)
    {
        foreach (var doctor in doctors)
        {
            if(doctor.Id == id)
            {
                doctors.Remove(doctor);
                return;
            }
        }
    }
    public void GetAll ()
    {
        foreach (var doctor in doctors)
        {
            System.Console.WriteLine($"Name: {doctor.FullName}\nSpecialization: {doctor.Specialization}\nId: {doctor.Id}");
        }
    }
}
