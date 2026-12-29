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
	/// WarpPosition, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IWarpPosition
	{
		/// <remarks>
		/// PosAndTotalDist: 'Vec4' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		IVec4 PosAndTotalDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// X: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		float X
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Z: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// </remarks>
		float Z
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
