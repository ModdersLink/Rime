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
	/// CollisionDescriptionList, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ICollisionDescriptionList :
		ICollisionDescriptionProvider
	{
		/// <remarks>
		/// Collisions: 'CollisionDefinitionStruct[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ICollisionDefinitionStruct> Collisions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
