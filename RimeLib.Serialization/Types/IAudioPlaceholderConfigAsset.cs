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
	/// AudioPlaceholderConfigAsset, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IAudioPlaceholderConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PlaceholderSound: 'SoundWaveAsset' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		ISoundWaveAsset? PlaceholderSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerateBuildError: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: true in Genesis.<br/>
		/// </remarks>
		bool GenerateBuildError
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayPlaceholderSound: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool PlayPlaceholderSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
