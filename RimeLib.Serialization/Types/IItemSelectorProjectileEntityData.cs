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
	/// ItemSelectorProjectileEntityData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IItemSelectorProjectileEntityData :
		IExplosionPackEntityData
	{
		/// <remarks>
		/// TimeToLiveUnselected: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 30.0 in PVZGW1.<br/>
		/// </remarks>
		float TimeToLiveUnselected
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'ItemProjectileData[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<IItemProjectileData> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalIconPixelOffset: 'Int32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 20 in PVZGW1.<br/>
		/// </remarks>
		int VerticalIconPixelOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
