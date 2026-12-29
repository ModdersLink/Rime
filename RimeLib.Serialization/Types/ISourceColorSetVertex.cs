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
	/// SourceColorSetVertex, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISourceColorSetVertex
	{
		/// <remarks>
		/// Indices: 'SourceColorSetIndex[]' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISourceColorSetIndex> Indices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MayaIndex: 'Int32' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Madden26, Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		int MayaIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
