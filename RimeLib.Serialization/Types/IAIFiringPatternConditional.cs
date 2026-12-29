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
	/// AIFiringPatternConditional, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAIFiringPatternConditional :
		IDataContainer
	{
		/// <remarks>
		/// FiringPatterns: 'AIFiringPatternCollectionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAIFiringPatternCollectionData? FiringPatterns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
