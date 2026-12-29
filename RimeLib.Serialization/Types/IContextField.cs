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
	/// ContextField, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IContextField :
		IDataContainer
	{
		/// <summary>
		/// The type of ContextField.ContextEntry, which differs between games.
		/// </summary>
		/// <remarks>
		/// Context: 'Context' from Genesis.<br/>
		/// ChallengeContext: 'ChallengeContext' from Roboto.<br/>
		/// </remarks>
		public union ContextEntryUnion(Context, ChallengeContext);

		/// <remarks>
		/// Name: 'CString' in Genesis, Roboto.<br/>
		/// Flags: LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: "" in Genesis, Roboto.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hyperlinks: 'CString[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<string> Hyperlinks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextEntry: 'Context' in Genesis, 'ChallengeContext' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		ContextEntryUnion ContextEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldEntry: 'Field' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		Field FieldEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
