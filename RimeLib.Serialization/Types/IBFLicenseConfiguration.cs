///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// BFLicenseConfiguration, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IBFLicenseConfiguration :
		ILicenseConfiguration
	{
		/// <remarks>
		/// GameOwnershipLicenses: 'BFLicenseToOwnershipMap[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IBFLicenseToOwnershipMap> GameOwnershipLicenses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EAAccess: 'EAAccessLicense[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IEAAccessLicense> EAAccess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
