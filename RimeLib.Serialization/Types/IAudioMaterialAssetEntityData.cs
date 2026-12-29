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
	/// AudioMaterialAssetEntityData, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// </remarks>
	public interface IAudioMaterialAssetEntityData :
		IAudioAssetEntityData
	{
		/// <remarks>
		/// SoundAssetTypeHash: 'UInt32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		uint SoundAssetTypeHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InSecondMaterial: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int InSecondMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstMaterial: 'MaterialDecl' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { Packed: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IMaterialDecl FirstMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InFirstMaterial: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int InFirstMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondMaterial: 'MaterialDecl' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, Morrison.<br/>
		/// Default: { Packed: 0 } in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IMaterialDecl SecondMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundAssetType: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string SoundAssetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
