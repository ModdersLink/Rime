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
	/// EcoApplyResourceManagerOverrideEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoApplyResourceManagerOverrideEntityData :
		IEcoApplyOverrideEntityData
	{
		/// <remarks>
		/// OverrideSettings: 'EcoResourceMgrSettings' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { PerClientHardLimitCost: -1, ServerHardLimitCost: -1 } in Morrison.<br/>
		/// </remarks>
		IEcoResourceMgrSettings OverrideSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
