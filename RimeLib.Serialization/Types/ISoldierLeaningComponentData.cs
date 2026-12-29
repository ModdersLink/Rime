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
	/// SoldierLeaningComponentData, declared in Casablanca, Havana, Kingston, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierLeaningComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Sideways: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float Sideways
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'SoldierLeaningBinding' in Casablanca, Havana, Kingston, Tunguska, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Havana, Tunguska, Warsaw.<br/>
		/// Default: { LeanSideways: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, Tunguska, { Lean: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Warsaw, { LeanSideways: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		ISoldierLeaningBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Over: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool Over
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerInput: 'Float32' in Havana, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Warsaw.<br/>
		/// Default: 0.0 in Havana, Warsaw.<br/>
		/// </remarks>
		float LocalPlayerInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
