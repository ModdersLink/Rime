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
	/// SourceColorSet, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISourceColorSet
	{
		/// <remarks>
		/// SourceColorSetName: 'CString' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden26, LayoutImmutable in Madden25.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		string SourceColorSetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Colors: 'SourceColorSetColor[]' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISourceColorSetColor> Colors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
