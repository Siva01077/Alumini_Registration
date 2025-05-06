using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace Alumini_Registration.Models
{
	public class AluminiDTO
	{
        public int AluminiId { get; set; }

        [Required(ErrorMessage ="AdmissionNumber is required")]
        public string AdmissionNumber {get; set; }
        [Required(ErrorMessage = "Email is required")]
        public String Email { get; set; }
        [Required(ErrorMessage = "Name of the Candidate is required")]
        public string StudentName { get; set; }
        [Required(ErrorMessage = "Branch is required")]
        public string Branch { get; set; }
        [Required(ErrorMessage = "Photopath is required attach a document")]
        public string PhotoPath { get; set; }

        [Required(ErrorMessage = "Attach proof of identity is required")]
        public string IdentityProof { get; set; }
        [Required(ErrorMessage = "Graduation is required select Graduation")]
        public string Graduation { get; set; }
        [Required(ErrorMessage = "AadharNumber is required")]
        public long AadharNumber { get; set; }
        [Required(ErrorMessage = "PAN Number is required")]
        public String panNumber { get; set; }
        [Required(ErrorMessage = "Contact Number is required")]
        public long ContactNumber { get; set; }
        [Required(ErrorMessage = "Current Status is required select a Option from Dropdown")]
        public String CurrentStatus { get; set; }
        [Required(ErrorMessage = "Placement Type is required select a Option from Dropdown")]
        public String PlacementType { get; set; }
        [Required(ErrorMessage = "Name of the Company is required")]
        public string NameOfTheCompany { get; set; }
        [Required(ErrorMessage = "Designation is required")]
        public String Designation { get; set; }
        [Required(ErrorMessage = "Annual Package is required")]
        public String AnnualPackage { get; set; }
        [Required(ErrorMessage = "Proof of Placement is required")]
        public String ProofOfPlacement { get; set; }
        [Required(ErrorMessage = "Studying In is required")]
        public String StudyingIn { get; set; }
        [Required(ErrorMessage = "  HSCourse_INDIA is required")]
        public String HSIndia_Course { get; set; }
        [Required(ErrorMessage = "Program and University India is required")]
        public String HSIndia_ProgramAndUniversity { get; set; }
        [Required(ErrorMessage = "Proof of HSCourse_INDIA is required")]
        public String HSIndia_ProofPath { get; set; }
        [Required(ErrorMessage = "HSCourse_ABROAD is required")]
        public String HSAbroad_Course { get; set; }
        [Required(ErrorMessage = "Program and University Abroad is required")]
        public String HSAbroad_ProgramAndUniversity { get; set; }
        [Required(ErrorMessage = "Proof of HSCourse_ABROAD is required")]
        public String HSAbroad_ProofPath { get; set; }
        [Required(ErrorMessage = "States_National_internation is required")]
        public String States_National_internation { get; set; }
        [Required(ErrorMessage = "ScoreCard_FilePath is required")]
        public String ScoreCard_FilePath { get; set; }
        [Required(ErrorMessage = "Entrepreneurship or StartUps is required")]
        public String EntrepreneurshipORstartUps { get; set; }
        [Required(ErrorMessage = "Proof of Entrepreneurship or StartUps is required")]
        public String ESProof { get; set; }
        [Required(ErrorMessage = "Other Occupations is required")]
        public String OtherOccupations { get; set; }
        [Required(ErrorMessage = "Area of Interest is required")]
        public String AreaOfInterest { get; set; }
        public string IdentityType { get; set; }

    }
}