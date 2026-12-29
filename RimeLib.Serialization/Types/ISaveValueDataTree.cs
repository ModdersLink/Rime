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
	/// SaveValueDataTree, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface ISaveValueDataTree :
		ITreeBase
	{
		/// <remarks>
		/// SaveValueSaves: 'TopLevelSaveValueObjects[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<ITopLevelSaveValueObjects?> SaveValueSaves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
