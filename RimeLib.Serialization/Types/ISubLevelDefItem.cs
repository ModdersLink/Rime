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
	/// SubLevelDefItem, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISubLevelDefItem
	{
		/// <remarks>
		/// SubWorldName: 'CString' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, Madden25, none in FC26, Madden26.<br/>
		/// Default: "" in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		string SubWorldName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubWorldData: 'DetachedSubWorldData' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IDetachedSubWorldData? SubWorldData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KeyId: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		int KeyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
