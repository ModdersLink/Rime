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
	/// NFSAnimatableSelectorEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSAnimatableSelectorEntityData :
		IEntityData
	{
		/// <remarks>
		/// Choices: 'NFSAnimatableChoiceData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<INFSAnimatableChoiceData?> Choices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
