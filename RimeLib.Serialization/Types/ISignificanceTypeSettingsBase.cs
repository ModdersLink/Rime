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
	/// SignificanceTypeSettingsBase, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISignificanceTypeSettingsBase :
		ISystemSettings
	{
		/// <remarks>
		/// Ultra: 'SignificanceDistributionPreset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Distribution: null } in Glacier.<br/>
		/// </remarks>
		ISignificanceDistributionPreset Ultra
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Low: 'SignificanceDistributionPreset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Distribution: null } in Glacier.<br/>
		/// </remarks>
		ISignificanceDistributionPreset Low
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Medium: 'SignificanceDistributionPreset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Distribution: null } in Glacier.<br/>
		/// </remarks>
		ISignificanceDistributionPreset Medium
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// High: 'SignificanceDistributionPreset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Distribution: null } in Glacier.<br/>
		/// </remarks>
		ISignificanceDistributionPreset High
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Quality: 'SignificanceQualityLevel' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2 in Glacier.<br/>
		/// </remarks>
		SignificanceQualityLevel Quality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignificanceDistribution: 'UInt16[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ushort> SignificanceDistribution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
