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
	/// AnimationIndicesArray, declared in FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IAnimationIndicesArray :
		IDataContainer
	{
		/// <remarks>
		/// AnimIndices: 'UInt16[]' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<ushort> AnimIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
