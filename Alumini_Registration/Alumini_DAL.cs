using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;
using Alumini_Registration.Models;

namespace Alumini_Registration.DAL
{
	public class Alumini_DAL
	{
		string ConnectionString = ConfigurationManager.AppSettings["conn"];
		public bool Insert(AluminiDTO alumini_data)
		{
			SqlConnection con = new SqlConnection(ConnectionString);
			con.Open();
			string SqlQuery = @"sp_InsertAlumini";
           SqlCommand cmd  = new SqlCommand(SqlQuery, con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AdmissionNumber", alumini_data.AdmissionNumber);
            cmd.Parameters.AddWithValue("@StudentName", alumini_data.StudentName);
            cmd.Parameters.AddWithValue("@Email", alumini_data.Email);
            cmd.Parameters.AddWithValue("@Branch", alumini_data.Branch);
            cmd.Parameters.AddWithValue("@PhotoPath", alumini_data.PhotoPath);
            cmd.Parameters.AddWithValue("@Graduation", alumini_data.Graduation);
            cmd.Parameters.AddWithValue("@AadharNumber", alumini_data.AadharNumber);
            cmd.Parameters.AddWithValue("@panNumber", string.IsNullOrEmpty(alumini_data.panNumber) ? DBNull.Value : (object)alumini_data.panNumber);
            cmd.Parameters.AddWithValue("@IdentityProof", alumini_data.IdentityProof);
            cmd.Parameters.AddWithValue("@CurrentStatus", alumini_data.CurrentStatus);
            cmd.Parameters.AddWithValue("@PlacementType", alumini_data.PlacementType);
            cmd.Parameters.AddWithValue("@NameOfTheCompany", alumini_data.NameOfTheCompany);
            cmd.Parameters.AddWithValue("@Designation", alumini_data.Designation);
            cmd.Parameters.AddWithValue("@AnnualPackage", alumini_data.AnnualPackage);
            cmd.Parameters.AddWithValue("@ContactNumber", alumini_data.ContactNumber);
            cmd.Parameters.AddWithValue("@HSIndia_Course", string.IsNullOrEmpty(alumini_data.HSIndia_Course) ? DBNull.Value : (object)alumini_data.HSIndia_Course);
            cmd.Parameters.AddWithValue("@HSIndia_ProgramAndUniversity", string.IsNullOrEmpty(alumini_data.HSIndia_ProgramAndUniversity) ? DBNull.Value : (object)alumini_data.HSIndia_ProgramAndUniversity);
            cmd.Parameters.AddWithValue("@HSIndia_ProofPath", string.IsNullOrEmpty(alumini_data.HSIndia_ProofPath) ? DBNull.Value : (object)alumini_data.HSIndia_ProofPath);
            cmd.Parameters.AddWithValue("@HSAbroad_Course", string.IsNullOrEmpty(alumini_data.HSAbroad_Course) ? DBNull.Value : (object)alumini_data.HSAbroad_Course);
            cmd.Parameters.AddWithValue("@HSAbroad_ProgramAndUniversity", string.IsNullOrEmpty(alumini_data.HSAbroad_ProgramAndUniversity) ? DBNull.Value : (object)alumini_data.HSAbroad_ProgramAndUniversity);
            cmd.Parameters.AddWithValue("@HSAbroad_ProofPath", string.IsNullOrEmpty(alumini_data.HSAbroad_ProofPath) ? DBNull.Value : (object)alumini_data.HSAbroad_ProofPath);
            cmd.Parameters.AddWithValue("@States_National_internation", alumini_data.States_National_internation);
            cmd.Parameters.AddWithValue("@ScoreCard_FilePath", alumini_data.ScoreCard_FilePath);
            cmd.Parameters.AddWithValue("@EntrepreneurshipORstartUps", alumini_data.EntrepreneurshipORstartUps);
            cmd.Parameters.AddWithValue("@ESProof", alumini_data.ESProof);
            cmd.Parameters.AddWithValue("@OtherOccupations", alumini_data.OtherOccupations);
            cmd.Parameters.AddWithValue("@AreaOfInterest", alumini_data.AreaOfInterest);
            int rowsaffected =cmd.ExecuteNonQuery();
            if(rowsaffected > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}