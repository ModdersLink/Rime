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
	/// RunControllerAsset, declared in FC25, FC26, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IRunControllerAsset :
		IControllerAsset
	{
		/// <summary>
		/// The type of RunControllerAsset.CadenceMap, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRunCadenceMap?: 'RunCadenceMap' from FC25, FC26.<br/>
		/// IList&lt;IRunCadenceMap?&gt;: 'RunCadenceMap[]' from Morrison.<br/>
		/// </remarks>
		public union CadenceMapUnion(IRunCadenceMap?, IList<IRunCadenceMap?>);

		/// <remarks>
		/// BlendAsset: 'BumbleBerryControllerAsset' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IBumbleBerryControllerAsset? BlendAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PriorityDatabase: 'PriorityDatabaseAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IPriorityDatabaseAsset? PriorityDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneOffDatabase: 'ContextDatabaseAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IContextDatabaseAsset? OneOffDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextPointer: 'PointerAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IPointerAsset? ContextPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CadenceOverride: 'FloatAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IFloatAsset? CadenceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CadenceMap: 'RunCadenceMap' in FC25, FC26, 'RunCadenceMap[]' in Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		CadenceMapUnion CadenceMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumDetails: 'Int32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		int NumDetails
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
