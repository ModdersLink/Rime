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
	/// HeroCrowdOutfit, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IHeroCrowdOutfit :
		IRenderInitData
	{
		/// <remarks>
		/// outfits: 'HeroCrowdOutfitInitData[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IHeroCrowdOutfitInitData?> outfits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// top: 'Asset[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAsset?> top
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// bottom: 'Asset[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAsset?> bottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// shoes: 'Asset[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAsset?> shoes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// outfit_type: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		int outfit_type
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
