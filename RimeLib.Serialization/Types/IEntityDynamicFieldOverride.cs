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
	/// EntityDynamicFieldOverride, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IEntityDynamicFieldOverride :
		IDataContainer
	{
		/// <remarks>
		/// OverrideName: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "PGS_RandomValue" in Contact.<br/>
		/// </remarks>
		string OverrideName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distribution: 'Distribution1D' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDistribution1D? Distribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
