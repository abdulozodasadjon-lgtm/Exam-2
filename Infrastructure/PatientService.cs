using Domain;

namespace Infrastructure;


public class PatientService
{
    List<Patient> patients = [];


    public void CreatePacient(Patient patient)
    {
        patients.Add(patient);
    }

    public void GetPatientById(int id)
    {
        foreach (var patient in patients)
        {
            if(patient.Id == id)
            {
                System.Console.WriteLine($"FullName:{patient.FullName}");
            }
        }
    }
    public void UpdatePatient(int id, string fullName)
    {
        foreach (var patient in patients)
        {
            if(patient.Id == id)
            {
                patient.FullName = fullName;
            }
        }
    }
    public void DeletePatient(int id)
    {
        foreach (var patient in patients)
        {
            if(patient.Id == id)
            {
                patients.Remove(patient);
                return;
            }
        }
    }
    public void SearchPatients(string keyword, int cnt)
    {
        foreach (var patient in patients)
        {
            if(patient.FullName == keyword)
            {
                System.Console.WriteLine($"Person{cnt}: {patient.FullName}\nId: {patient.Id}");
                cnt ++;
            }
        }
    }
    public void GetAll ()
    {
        foreach (var patient in patients)
        {
            System.Console.WriteLine($"Name: {patient.FullName}\nId: {patient.Id}");
        }
    }
}