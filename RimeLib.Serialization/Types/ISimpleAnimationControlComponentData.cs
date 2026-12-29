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
	/// SimpleAnimationControlComponentData, declared in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISimpleAnimationControlComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <remarks>
		/// Binding: 'SimpleAnimationControlBinding' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable in Casablanca, none in DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: { LocoTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, DAI, Havana, Tunguska, Warsaw, { LocoTarget: { AssetId: -1 } } in Venice.<br/>
		/// </remarks>
		ISimpleAnimationControlBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationEntitySpacePriority: 'Int32' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0 in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int AnimationEntitySpacePriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Run: 'Boolean' in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, DAI, Havana, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool Run
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
