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
	/// BoneOffsetData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBoneOffsetData :
		IDataContainer
	{
		/// <remarks>
		/// BoneIds: 'UInt32[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<uint> BoneIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoneOffsets: 'Vec3[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IVec3> BoneOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
