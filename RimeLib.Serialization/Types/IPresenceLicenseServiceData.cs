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
	/// PresenceLicenseServiceData, declared in Excalibur, Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Roboto.<br/>
	/// </remarks>
	public interface IPresenceLicenseServiceData :
		IPresenceServiceData
	{
		/// <remarks>
		/// NucleusUsages: 'LicenseNucleusUsage[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ILicenseNucleusUsage> NucleusUsages
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
