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
	/// BeyondMapDeckData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondMapDeckData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DeckRotation: 'Vec3' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec3 DeckRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapDeckIcon: 'TextureAsset' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITextureAsset? MapDeckIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Floors: 'BeyondMapFloorData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBeyondMapFloorData?> Floors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeckIcon: 'TextureAsset' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITextureAsset? DeckIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapLockedDeckIcon: 'TextureAsset' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITextureAsset? MapLockedDeckIcon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeckName: 'BWLocalizedStringReference' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { StringId: 0 } in Beyond.<br/>
		/// </remarks>
		IBWLocalizedStringReference DeckName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UniqueDeckId: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int UniqueDeckId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
