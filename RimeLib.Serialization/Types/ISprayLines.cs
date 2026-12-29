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
	/// SprayLines, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface ISprayLines
	{
		/// <remarks>
		/// Lines: 'Line[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<ILine> Lines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumLines: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int NumLines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
