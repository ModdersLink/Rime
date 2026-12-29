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
	/// OpticksCustomCategory, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksCustomCategory :
		IAsset
	{
		/// <remarks>
		/// CategoryColor: 'Vec3' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 CategoryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryTitle: 'CString' in FC25, FC26, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26.<br/>
		/// </remarks>
		string CategoryTitle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CategoryGUID: 'Guid' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in FC25, FC26.<br/>
		/// </remarks>
		Guid CategoryGUID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeInMb: 'Int32' in FC25, FC26, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int SizeInMb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
