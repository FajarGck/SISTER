	using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace WcfCalculator_A065
{
	[ServiceContract]
	public interface ICalculator
	{
		[OperationContract]
		int tambah(int a, int b);

        [OperationContract]
        double bagi(double a, double b);

        [OperationContract]
        int kali(int a, int b);

        [OperationContract]
        int kurang(int a, int b);
    }


	// Use a data contract as illustrated in the sample below to add composite types to service operations.
	[DataContract]
	public class CompositeType
	{
		bool boolValue = true;
		string stringValue = "Hello ";

		[DataMember]
		public bool BoolValue
		{
			get { return boolValue; }
			set { boolValue = value; }
		}

		[DataMember]
		public string StringValue
		{
			get { return stringValue; }
			set { stringValue = value; }
		}
	}
}
