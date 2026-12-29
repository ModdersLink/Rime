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
	/// ParallelSchematicsEntityData, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface IParallelSchematicsEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 0 in Incom, Whiteshark.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Input: 'ParallelSchematicsInput[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<IParallelSchematicsInput> Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParallelDebugName: 'CString' in Incom, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: "UnknownName" in Incom, Whiteshark.<br/>
		/// </remarks>
		string ParallelDebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'ParallelSchematicsMode' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 1 in Incom, Whiteshark.<br/>
		/// </remarks>
		ParallelSchematicsMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunOnlyInPass: 'UpdatePass' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: 9 in Incom, Whiteshark.<br/>
		/// </remarks>
		UpdatePass RunOnlyInPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterOutNonUniquePropertyChanges: 'Boolean' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: true in Incom, Whiteshark.<br/>
		/// </remarks>
		bool FilterOutNonUniquePropertyChanges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunCustomUpdater: 'Boolean' in Incom, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Whiteshark.<br/>
		/// Default: false in Incom, Whiteshark.<br/>
		/// </remarks>
		bool RunCustomUpdater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
