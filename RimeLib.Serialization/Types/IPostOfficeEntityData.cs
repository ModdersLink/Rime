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
	/// PostOfficeEntityData, declared in FC25, Genesis, Madden25, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Genesis, Madden25, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IPostOfficeEntityData :
		IEntityData,
		IPostOfficeData
	{
		/// <remarks>
		/// PostOfficeBoxDescriptions: 'PostOfficeBoxDescription[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IPostOfficeBoxDescription?> PostOfficeBoxDescriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
