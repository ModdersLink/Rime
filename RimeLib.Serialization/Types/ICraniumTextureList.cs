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
	/// CraniumTextureList, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumTextureList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Textures: 'CraniumTextureData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ICraniumTextureData> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
