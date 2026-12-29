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
	/// PhotoDisplayInfoArray, declared in FC25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25.<br/>
	/// </remarks>
	public interface IPhotoDisplayInfoArray :
		IDataContainer
	{
		/// <remarks>
		/// PhotoArray: 'PhotoDisplayInfo[]' in FC25.<br/>
		/// Flags: none in FC25.<br/>
		/// </remarks>
		IList<IPhotoDisplayInfo?> PhotoArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
