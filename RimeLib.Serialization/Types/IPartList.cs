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
	/// PartList, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW.<br/>
	/// </remarks>
	public interface IPartList
	{
		/// <remarks>
		/// UnlockAssets: 'PartUnlock[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IPartUnlock> UnlockAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseEqualProbability: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		bool UseEqualProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
