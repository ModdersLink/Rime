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
	/// LookupIndirectTextPosEntityData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ILookupIndirectTextPosEntityData :
		IEntityData
	{
		/// <remarks>
		/// TextPositions: 'IndirectTextPositionLookupAsset' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IIndirectTextPositionLookupAsset? TextPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextId: 'Int32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		int TextId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
