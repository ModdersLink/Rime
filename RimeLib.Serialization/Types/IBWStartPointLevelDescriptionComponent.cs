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
	/// BWStartPointLevelDescriptionComponent, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWStartPointLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// Ids: 'Int32[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<int> Ids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transforms: 'LinearTransform[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ILinearTransform> Transforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
