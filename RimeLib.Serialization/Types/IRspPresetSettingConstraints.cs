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
	/// RspPresetSettingConstraints, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface IRspPresetSettingConstraints
	{
		/// <remarks>
		/// SettingRange: 'RspPresetSettingRangeOverride' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Key: "", Min: 0, Max: 1 } in Havana.<br/>
		/// </remarks>
		IRspPresetSettingRangeOverride SettingRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstrainingSettings: 'RspPresetSettingRangeOverride[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<IRspPresetSettingRangeOverride> ConstrainingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfRangeErrorHeaderText: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string OutOfRangeErrorHeaderText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutOfRangeErrorDescText: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string OutOfRangeErrorDescText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepSize: 'Int16' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		short StepSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
