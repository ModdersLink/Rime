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
	/// OppositeSideMaxResistance, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IOppositeSideMaxResistance
	{
		/// <remarks>
		/// OppositeMaxResistance: 'OppositeSideCurrentResistance[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IOppositeSideCurrentResistance> OppositeMaxResistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
