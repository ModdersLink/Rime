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
	/// BoolProvider_CanUseGear, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_CanUseGear :
		IBoolProvider
	{
		/// <remarks>
		/// ActionIdentifier: 'ActionIdentifier' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Tags: { Tags: null }, SourceEntity: 0, ActionBundleGuid: "00000000-0000-0000-0000-000000000000", Alias: { Hash: 0 }, ActionIndex: -1, IgnoreConcurrentActions: false, IgnoreNoInputActions: false } in Morrison.<br/>
		/// </remarks>
		IActionIdentifier ActionIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Gear: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? Gear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckBranches: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool CheckBranches
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckCooldown: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool CheckCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
