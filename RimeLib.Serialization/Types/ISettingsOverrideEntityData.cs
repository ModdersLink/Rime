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
	/// SettingsOverrideEntityData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface ISettingsOverrideEntityData :
		IEntityData
	{
		/// <remarks>
		/// Settings: 'SettingsOverrideCategory[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<ISettingsOverrideCategory> Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnDestroy: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: true in Excalibur, Roboto.<br/>
		/// </remarks>
		bool ResetOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
