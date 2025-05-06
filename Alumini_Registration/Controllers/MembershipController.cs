using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Alumini_Registration.Models;
using Alumini_Registration.DAL;

namespace Alumini_Registration.Controllers
{
    public class MembershipController : Controller
    {
        // GET: Membership
        public ActionResult Mainpage()
        {
            return View();
        }
        public ActionResult Registration()
        {
            return View();
        }
        public ActionResult Registration1()
        {


            return View();

        }
        public ActionResult Registration2()
        {


            return View();

        }
        public ActionResult Registration3()
        {
            return View();
        }
        public ActionResult Registration4()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SaveStep1(AluminiDTO step1Data)
        {
            Session["Step1"] = step1Data; 
            return Json(new { success = true });
        }

       
        [HttpPost]
        public ActionResult SaveStep2(AluminiDTO step2Data)
        {
            Session["Step2"] = step2Data; 
            return Json(new { success = true });
        }

        // Save Step 3 Data
        [HttpPost]
        public ActionResult SaveStep3(AluminiDTO step3Data)
        {
            Session["Step3"] = step3Data; 
            return Json(new { success = true });
        }


        [HttpPost]
        public ActionResult SubmitAllSteps(AluminiDTO step4Data)
        {
            var step1 = Session["Step1"] as AluminiDTO;
            var step2 = Session["Step2"] as AluminiDTO;
            var step3 = Session["Step3"] as AluminiDTO;

           
            var completeData = new AluminiDTO
            {
                AdmissionNumber = step1.AdmissionNumber,
                StudentName = step1.StudentName,
                Email = step1.Email,
                Branch = step1.Branch,
                PhotoPath = step1.PhotoPath,
                Graduation = step1.Graduation,
                AadharNumber = step1.AadharNumber,
                panNumber = step1.panNumber,
                IdentityProof = step1.IdentityProof,

                CurrentStatus = step2.CurrentStatus,
                PlacementType = step2.PlacementType,
                NameOfTheCompany = step2.NameOfTheCompany,
                Designation = step2.Designation,
                AnnualPackage = step2.AnnualPackage,
                ContactNumber = step2.ContactNumber,

                HSIndia_Course = step3.HSIndia_Course,
                HSIndia_ProgramAndUniversity = step3.HSIndia_ProgramAndUniversity,
                HSIndia_ProofPath = step3.HSIndia_ProofPath,
                HSAbroad_Course = step3.HSAbroad_Course,
                HSAbroad_ProgramAndUniversity = step3.HSAbroad_ProgramAndUniversity,
                HSAbroad_ProofPath = step3.HSAbroad_ProofPath,
                States_National_internation = step3.States_National_internation,
                ScoreCard_FilePath = step3.ScoreCard_FilePath,

                EntrepreneurshipORstartUps = step4Data.EntrepreneurshipORstartUps,
                ESProof = step4Data.ESProof,
                OtherOccupations = step4Data.OtherOccupations,
                AreaOfInterest = step4Data.AreaOfInterest
            };

            Alumini_DAL obj = new Alumini_DAL();
            bool isInserted = obj.Insert(completeData);
            if (isInserted)
            {
                Session.Remove("Step1");
                Session.Remove("Step2");
                Session.Remove("Step3");
            }
            return Json(isInserted, JsonRequestBehavior.AllowGet);
        }


    }
}

