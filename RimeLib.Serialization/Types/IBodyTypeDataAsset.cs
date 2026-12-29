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
	/// BodyTypeDataAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IBodyTypeDataAsset :
		IAntAsset
	{
		/// <summary>
		/// The type of BodyTypeDataAsset.BodyType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBodyTypeData&gt;: 'BodyTypeData[]' from FC25.<br/>
		/// Void: 'Void' from FC26.<br/>
		/// </remarks>
		public union BodyTypeUnion(IList<IBodyTypeData>, Void);

		/// <remarks>
		/// BodyType: 'BodyTypeData[]' in FC25, 'Void' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		BodyTypeUnion BodyType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
