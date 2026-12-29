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
	/// CraniumPSDBucketIndexList, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumPSDBucketIndexList :
		IAsset
	{
		/// <remarks>
		/// IndexAsset: 'Indices' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { IndexList: null } in FC25, FC26.<br/>
		/// </remarks>
		IIndices IndexAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
